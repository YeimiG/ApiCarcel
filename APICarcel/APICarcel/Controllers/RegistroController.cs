using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APICarcel.Models;
using APICarcel.DTO;
using BCrypt.Net;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace APICarcel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public UserController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // ----------------------------------------------------------------------------------
        // LEER (R) - Lista de Usuarios
        // GET: api/User/Lista
        // ----------------------------------------------------------------------------------
        [HttpGet]
        [Route("Lista")]
        // ⚠️ Debería estar protegido: [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAll()
        {
            // Nota: Es mejor no devolver la columna Contrasena en las listas.
            var users = await _dbContext.Usuarios
                .Select(u => new
                {
                    u.IdUsuario,
                    u.NombreUsuario,
                    u.Correo,
                    u.IdPermiso,
                    u.CreadoEn
                })
                .ToListAsync();
            return StatusCode(StatusCodes.Status200OK, users);
        }

        // ----------------------------------------------------------------------------------
        // LOGIN (R - Autenticación)
        // POST: api/User/Login
        // ----------------------------------------------------------------------------------
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] APICarcel.DTO.Login credenciales)
        {
            // 1. Validar DTO
            if (credenciales == null || string.IsNullOrEmpty(credenciales.Usuario) || string.IsNullOrEmpty(credenciales.Clave))
            {
                return BadRequest(new { mensaje = "Datos de inicio de sesión incompletos." });
            }

            // 2. Buscar al usuario por NombreUsuario (según tu DTO Login)
            var user = await _dbContext.Usuarios
                .FirstOrDefaultAsync(u => u.NombreUsuario == credenciales.Usuario);

            // 3. Verificación de existencia
            if (user == null)
            {
                // Mensaje genérico por seguridad
                return Unauthorized(new { mensaje = "Credenciales incorrectas." });
            }

            // 4. Verificación de Contraseña con BCrypt
            if (!BCrypt.Net.BCrypt.Verify(credenciales.Clave, user.Contrasena))
            {
                return Unauthorized(new { mensaje = "Credenciales incorrectas." });
            }

            // 5. Actualizar la fecha de último inicio de sesión y guardar
            user.UltimoInicio = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            // 6. Retornar información
            return Ok(new
            {
                mensaje = "Inicio de sesión exitoso",
                userId = user.IdUsuario,
                Usuario = user.NombreUsuario,
                IdPermiso = user.IdPermiso // Importante para la interfaz
            });
        }

        // ----------------------------------------------------------------------------------
        // CREAR (C) - Registro de Estudiantes (Usa el DTO Registro)
        // POST: api/User/Nuevo
        // ----------------------------------------------------------------------------------
        [HttpPost]
        [Route("Nuevo")]
        public async Task<IActionResult> Registrar([FromBody] Registro registro) // ⬅️ Cambiado para usar el DTO 'Registro'
        {
            // Validar que el correo no esté registrado
            if (await _dbContext.Usuarios.AnyAsync(u => u.Correo == registro.Email))
            {
                return BadRequest(new { mensaje = "El correo ya está registrado." });
            }

            // Hashing de Contraseña
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(registro.Password);

            // Creación del objeto Usuario (adaptando nombres del DTO a nombres del modelo)
            var nuevoEstudiante = new Usuario
            {
                // IdUsuario es IDENTITY(1,1) INT, no se asigna Guid.
                NombreUsuario = registro.Username,
                Correo = registro.Email,
                Contrasena = hashedPassword, // Propiedad 'Contrasena' del modelo
                CreadoEn = DateTime.UtcNow,
                // id_permiso se omite, se usa el DEFAULT ('estudiante')
            };

            _dbContext.Usuarios.Add(nuevoEstudiante);
            await _dbContext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new { mensaje = "Estudiante registrado exitosamente", userId = nuevoEstudiante.IdUsuario });
        }

        // ----------------------------------------------------------------------------------
        // ACTUALIZAR (U) - Editar
        // PUT: api/User/Editar
        // ----------------------------------------------------------------------------------
        [HttpPut]
        [Route("Editar")]
        // ⚠️ DEBE ESTAR PROTEGIDO
        public async Task<IActionResult> Update([FromBody] Usuario usuarioEditado) // ⬅️ Usando el modelo Usuario
        {
            var existingUser = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.IdUsuario == usuarioEditado.IdUsuario); // ⬅️ Buscando por IdUsuario INT

            if (existingUser == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            // Actualización de campos
            existingUser.NombreUsuario = usuarioEditado.NombreUsuario;
            existingUser.Correo = usuarioEditado.Correo;
            existingUser.IdPermiso = usuarioEditado.IdPermiso; // ⚠️ Solo para admins

            // Actualizar Contraseña SOLO si se proporciona una nueva y válida (no un hash viejo)
            if (!string.IsNullOrEmpty(usuarioEditado.Contrasena) && usuarioEditado.Contrasena.Length < 60)
            {
                // Se asume que si la cadena es corta, es una contraseña nueva en texto plano.
                existingUser.Contrasena = BCrypt.Net.BCrypt.HashPassword(usuarioEditado.Contrasena);
            }
            existingUser.UltimoInicio = usuarioEditado.UltimoInicio;

            _dbContext.Usuarios.Update(existingUser);
            await _dbContext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, new { mensaje = "Usuario actualizado" });
        }

        // ----------------------------------------------------------------------------------
        // ELIMINAR (D) - Eliminar por ID
        // DELETE: api/User/Eliminar/{id}
        // ----------------------------------------------------------------------------------
        [HttpDelete]
        [Route("Eliminar/{id:int}")] // ⬅️ Usamos {id:int}
        // ⚠️ DEBE ESTAR PROTEGIDO
        public async Task<IActionResult> Delete(int id) // ⬅️ Recibiendo ID como int
        {
            var user = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.IdUsuario == id);

            if (user == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            _dbContext.Usuarios.Remove(user);
            await _dbContext.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, new { mensaje = "Usuario eliminado" });
        }
    }
}