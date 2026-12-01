using SQLite;
using Accordo_AvanceMAUI.Models;

namespace Accordo_AvanceMAUI.Services
{
    public static class AccordoDatabaseService
    {
        private static SQLiteAsyncConnection? _db;

        private static async Task<SQLiteAsyncConnection> GetDbAsync()
        {
            if (_db != null) return _db;

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "accordo_v1.db3");
            _db = new SQLiteAsyncConnection(dbPath);

            await _db.CreateTableAsync<Usuario>();
            await _db.CreateTableAsync<ConfiguracionBase>();
            await _db.CreateTableAsync<RecintoDb>();
            await _db.CreateTableAsync<Cliente>();
            await _db.CreateTableAsync<EstatusEvento>();
            await _db.CreateTableAsync<Evento>();
            await _db.CreateTableAsync<EventoMusico>();
            await _db.CreateTableAsync<MensajeEvento>();

            await SembrarDatosInicialesAsync(_db);
            return _db;
        }

        private static async Task SembrarDatosInicialesAsync(SQLiteAsyncConnection db)
        {
            if (await db.Table<Usuario>().CountAsync() == 0)
            {
                await db.InsertAllAsync(new List<Usuario>
                {
                    new() { NombreCompleto = "Administrador General", NombreUsuario = "admin", Correo = "admin@accordo.mx", PasswordHash = "Accordo2026!", Rol = "Admin", Telefono = "8180000001", WhatsApp = "8180000001", DebeCambiarPassword = false, Activo = true },
                    new() { NombreCompleto = "Coordinador Musical", NombreUsuario = "coord", Correo = "coord@accordo.mx", PasswordHash = "Accordo2026!", Rol = "Coordinador", Telefono = "8180000002", WhatsApp = "8180000002", Instrumento = "Piano", DebeCambiarPassword = false, Activo = true },
                    new() { NombreCompleto = "Carlos Músico (Violín)", NombreUsuario = "musico", Correo = "musico@accordo.mx", PasswordHash = "Accordo2026!", Rol = "Músico", Telefono = "8180000003", WhatsApp = "8180000003", Instrumento = "Violín", DebeCambiarPassword = false, Activo = true },
                    new() { NombreCompleto = "Laura Músico (Cello)", NombreUsuario = "musico2", Correo = "musico2@accordo.mx", PasswordHash = "Accordo2026!", Rol = "Músico", Telefono = "8180000004", WhatsApp = "8180000004", Instrumento = "Violonchelo", DebeCambiarPassword = false, Activo = true },
                    new() { NombreCompleto = "Cliente Demo", NombreUsuario = "cliente", Correo = "cliente@accordo.mx", PasswordHash = "Accordo2026!", Rol = "Cliente", Telefono = "8180000005", WhatsApp = "8180000005", DebeCambiarPassword = false, Activo = true }
                });
            }

            var config = await db.FindAsync<ConfiguracionBase>(1);
            if (config == null)
            {
                config = new ConfiguracionBase
                {
                    Id = 1,
                    Direccion = "Av. Benito Juárez & Av. José Silvestre Aramberri, Centro, Monterrey, Nuevo León",
                    Latitud = 25.676175,
                    Longitud = -100.314400
                };
                await db.InsertAsync(config);
            }
            App.UbicacionBaseDireccion = config.Direccion;
            App.UbicacionBaseLat = config.Latitud;
            App.UbicacionBaseLng = config.Longitud;

            if (await db.Table<EstatusEvento>().CountAsync() == 0)
            {
                await db.InsertAllAsync(new List<EstatusEvento>
                {
                    new() { Nombre = "Borrador", Descripcion = "Con conflictos con otros eventos" },
                    new() { Nombre = "Cotizar", Descripcion = "Pendiente de aprobación o anticipo" },
                    new() { Nombre = "Programado", Descripcion = "Aprobado por cliente, pendiente de confirmar músicos" },
                    new() { Nombre = "Confirmado", Descripcion = "Aprobado y con todos los músicos confirmados" },
                    new() { Nombre = "En Curso", Descripcion = "Evento en ejecución el día programado" },
                    new() { Nombre = "Finalizado", Descripcion = "Ejecutado en el tiempo programado" },
                    new() { Nombre = "Cancelado", Descripcion = "Cancelado definitivamente" },
                    new() { Nombre = "Suspendido", Descripcion = "En duda si se cancela o reprograma" }
                });
            }

            if (await db.Table<RecintoDb>().CountAsync() == 0)
            {
                var iniciales = RecintosData.ListaRecintos;
                var listaDb = iniciales.Select(r => new RecintoDb
                {
                    TipoRecinto = r.TipoRecinto,
                    NombreRecinto = r.NombreRecinto,
                    Calle = r.Calle,
                    NumeroExterior = r.NumeroExterior,
                    NumeroInterior = r.NumeroInterior,
                    Entrecalles = r.Entrecalles,
                    Colonia = r.Colonia,
                    Municipio = r.Municipio,
                    Estado = r.Estado,
                    CodigoPostal = r.CodigoPostal,
                    Latitud = r.Latitud,
                    Longitud = r.Longitud,
                    Telefono = r.Telefono,
                    NombreContacto = r.NombreContacto
                }).ToList();
                await db.InsertAllAsync(listaDb);
            }
        }

        // CU1
        public static async Task<Usuario?> ValidarLoginAsync(string usuarioOCorreo, string password)
        {
            var db = await GetDbAsync();
            string criterio = usuarioOCorreo.Trim().ToLowerInvariant();
            var usuarios = await db.Table<Usuario>().Where(u => u.Activo).ToListAsync();
            return usuarios.FirstOrDefault(u =>
                (u.NombreUsuario.ToLowerInvariant() == criterio || u.Correo.ToLowerInvariant() == criterio) &&
                u.PasswordHash == password);
        }

        public static async Task ActualizarPasswordAsync(int usuarioId, string nuevaPassword)
        {
            var db = await GetDbAsync();
            var usuario = await db.FindAsync<Usuario>(usuarioId);
            if (usuario != null)
            {
                usuario.PasswordHash = nuevaPassword;
                usuario.DebeCambiarPassword = false;
                await db.UpdateAsync(usuario);
            }
        }

        // CU2
        public static async Task<(bool Exito, string Mensaje)> CrearUsuarioAsync(Usuario nuevo)
        {
            var db = await GetDbAsync();
            string userLower = nuevo.NombreUsuario.ToLowerInvariant();
            string mailLower = nuevo.Correo.ToLowerInvariant();
            var existentes = await db.Table<Usuario>().ToListAsync();

            if (existentes.Any(u => u.NombreUsuario.ToLowerInvariant() == userLower || u.Correo.ToLowerInvariant() == mailLower))
                return (false, "El nombre de usuario o correo ya existe.");

            await db.InsertAsync(nuevo);
            return (true, $"Usuario '{nuevo.NombreUsuario}' registrado correctamente.");
        }

        public static async Task<List<Usuario>> ObtenerMusicosAsync()
        {
            var db = await GetDbAsync();
            return await db.Table<Usuario>().Where(u => u.Activo && (u.Rol == "Músico" || u.Rol == "Musico" || u.Rol == "Coordinador")).ToListAsync();
        }

        // CU3
        public static async Task GuardarUbicacionBaseAsync(string direccion, double lat, double lng)
        {
            var db = await GetDbAsync();
            var config = new ConfiguracionBase { Id = 1, Direccion = direccion, Latitud = lat, Longitud = lng };
            await db.InsertOrReplaceAsync(config);

            App.UbicacionBaseDireccion = direccion;
            App.UbicacionBaseLat = lat;
            App.UbicacionBaseLng = lng;
        }

        // CU5
        public static async Task<List<RecintoDb>> ObtenerRecintosAsync()
        {
            var db = await GetDbAsync();
            return await db.Table<RecintoDb>().ToListAsync();
        }

        public static async Task AgregarRecintoAsync(RecintoDb recinto)
        {
            var db = await GetDbAsync();
            await db.InsertAsync(recinto);
        }

        // CU6
        public static async Task<List<Cliente>> ObtenerClientesAsync()
        {
            var db = await GetDbAsync();
            return await db.Table<Cliente>().ToListAsync();
        }

        public static async Task<int> GuardarClienteAsync(Cliente cliente)
        {
            var db = await GetDbAsync();
            await db.InsertAsync(cliente);
            return cliente.Id;
        }

        // CU4
        public static async Task<(bool Exito, string Mensaje, string EstatusFinal)> RegistrarEventoAsync(Evento nuevo)
        {
            var db = await GetDbAsync();
            var activos = await db.Table<Evento>()
                .Where(e => e.Estatus != "Cancelado" && e.Estatus != "Finalizado")
                .ToListAsync();

            DateTime inicioNuevo = nuevo.FechaHoraInicio;
            DateTime finNuevo = inicioNuevo.AddMinutes(nuevo.DuracionMinutos + nuevo.TiempoTrasladoMin);

            bool hayConflicto = activos.Any(e =>
            {
                DateTime inicioExistente = e.FechaHoraInicio;
                DateTime finExistente = inicioExistente.AddMinutes(e.DuracionMinutos + e.TiempoTrasladoMin);
                return inicioNuevo < finExistente && finNuevo > inicioExistente;
            });

            if (hayConflicto)
                nuevo.Estatus = "Borrador";

            await db.InsertAsync(nuevo);

            string msg = hayConflicto
                ? $"Se detectó conflicto de horario con otro evento. Guardado como 'Borrador' (ID #{nuevo.Id})."
                : $"Evento #{nuevo.Id} registrado correctamente con estatus '{nuevo.Estatus}'.";

            return (true, msg, nuevo.Estatus);
        }

        public static async Task<List<Evento>> ObtenerEventosAsync()
        {
            var db = await GetDbAsync();
            return await db.Table<Evento>().OrderBy(e => e.FechaHoraInicio).ToListAsync();
        }

        // CU7
        public static async Task<List<EventoMusico>> ObtenerMusicosDeEventoAsync(int eventoId)
        {
            var db = await GetDbAsync();
            return await db.Table<EventoMusico>().Where(em => em.EventoId == eventoId).ToListAsync();
        }

        public static async Task<string> VerificarTraslapeMusicoAsync(int musicoId, Evento eventoObjetivo, RecintoDb? recintoObjetivo, List<RecintoDb> todosRecintos)
        {
            var db = await GetDbAsync();
            var asignaciones = await db.Table<EventoMusico>().Where(em => em.MusicoId == musicoId).ToListAsync();
            if (asignaciones.Count == 0) return string.Empty;

            var idsEventos = asignaciones.Select(a => a.EventoId).ToHashSet();
            var otrosEventos = (await db.Table<Evento>().ToListAsync())
                .Where(e => idsEventos.Contains(e.Id) && e.Id != eventoObjetivo.Id && e.Estatus != "Cancelado" && e.Estatus != "Finalizado")
                .ToList();

            foreach (var otro in otrosEventos)
            {
                double minTrasladoEntreEventos = 30;
                var recOtro = todosRecintos.FirstOrDefault(r => r.Id == otro.RecintoId);
                if (recOtro != null && recintoObjetivo != null)
                {
                    var traslado = EstimadorTrasladosMonterrey.CalcularTraslado(recOtro.Latitud, recOtro.Longitud, recintoObjetivo.Latitud, recintoObjetivo.Longitud);
                    minTrasladoEntreEventos = Math.Max(15, traslado.TiempoHoraPicoMinutos);
                }

                DateTime inicioOtro = otro.FechaHoraInicio;
                DateTime finOtroConTraslado = inicioOtro.AddMinutes(otro.DuracionMinutos + minTrasladoEntreEventos);

                DateTime inicioObj = eventoObjetivo.FechaHoraInicio;
                DateTime finObjConTraslado = inicioObj.AddMinutes(eventoObjetivo.DuracionMinutos + minTrasladoEntreEventos);

                if (inicioObj < finOtroConTraslado && finObjConTraslado > inicioOtro)
                {
                    return $"Conflicto con Evento #{otro.Id} ({otro.FechaHoraInicio:HH:mm}) + {Math.Ceiling(minTrasladoEntreEventos)} min traslado";
                }
            }
            return string.Empty;
        }

        public static async Task GuardarAsignacionMusicosAsync(int eventoId, List<int> musicoIds)
        {
            var db = await GetDbAsync();
            var actuales = await db.Table<EventoMusico>().Where(em => em.EventoId == eventoId).ToListAsync();
            foreach (var item in actuales)
                await db.DeleteAsync(item);

            foreach (int mId in musicoIds)
                await db.InsertAsync(new EventoMusico { EventoId = eventoId, MusicoId = mId, Confirmado = true });
        }

        // CU8
        public static async Task ActualizarEstatusEventoAsync(int eventoId, string nuevoEstatus)
        {
            var db = await GetDbAsync();
            var ev = await db.FindAsync<Evento>(eventoId);
            if (ev != null)
            {
                ev.Estatus = nuevoEstatus;
                await db.UpdateAsync(ev);
            }
        }

        // CU9
        public static async Task<List<Evento>> ObtenerEventosParaMusicoAsync(int musicoId)
        {
            var db = await GetDbAsync();
            var asignaciones = await db.Table<EventoMusico>().Where(em => em.MusicoId == musicoId).ToListAsync();
            var ids = asignaciones.Select(a => a.EventoId).ToHashSet();
            var estadosVisibles = new HashSet<string> { "Confirmado", "En Curso", "Finalizado", "Suspendido", "Cancelado" };

            return (await db.Table<Evento>().OrderBy(e => e.FechaHoraInicio).ToListAsync())
                .Where(e => ids.Contains(e.Id) && estadosVisibles.Contains(e.Estatus))
                .ToList();
        }

        // CU10
        public static async Task<List<MensajeEvento>> ObtenerMensajesEventoAsync(int eventoId)
        {
            var db = await GetDbAsync();
            return await db.Table<MensajeEvento>().Where(m => m.EventoId == eventoId).OrderBy(m => m.FechaEnvio).ToListAsync();
        }

        public static async Task EnviarMensajeEventoAsync(MensajeEvento mensaje)
        {
            var db = await GetDbAsync();
            await db.InsertAsync(mensaje);
        }
    }
}