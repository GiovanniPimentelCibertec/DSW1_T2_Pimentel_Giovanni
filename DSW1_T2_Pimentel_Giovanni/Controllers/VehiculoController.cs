using System.Data;
using DSW1_T2_Pimentel_Giovanni.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_Pimentel_Giovanni.Controllers
{
    public class VehiculoController : Controller
    {
        private const int FilasPorPagina = 5;

        private readonly string _cadenaConexion;

        public VehiculoController(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaConexion")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'CadenaConexion'.");
        }

        [NonAction]
        public IEnumerable<Vehiculo> ListarVehiculos()
        {
            var lista = new List<Vehiculo>();
            using var cn = new SqlConnection(_cadenaConexion);
            using var cmd = new SqlCommand("dbo.usp_ListarVehiculos", cn) { CommandType = CommandType.StoredProcedure };
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(MapearVehiculo(dr));
            }
            return lista;
        }

        [NonAction]
        public IEnumerable<Vehiculo> BuscarVehiculos(string marca, string modelo)
        {
            var lista = new List<Vehiculo>();
            using var cn = new SqlConnection(_cadenaConexion);
            using var cmd = new SqlCommand("dbo.usp_BuscarVehiculos", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = marca;
            cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = modelo;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(MapearVehiculo(dr));
            }
            return lista;
        }

        private Vehiculo? ObtenerVehiculo(int id)
        {
            using var cn = new SqlConnection(_cadenaConexion);
            using var cmd = new SqlCommand("dbo.usp_ObtenerVehiculo", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? MapearVehiculo(dr) : null;
        }

        private int RegistrarVehiculo(Vehiculo vehiculo)
        {
            using var cn = new SqlConnection(_cadenaConexion);
            using var cmd = new SqlCommand("dbo.usp_RegistrarVehiculo", cn) { CommandType = CommandType.StoredProcedure };
            AgregarParametros(cmd, vehiculo);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private int ActualizarVehiculo(Vehiculo vehiculo)
        {
            using var cn = new SqlConnection(_cadenaConexion);
            using var cmd = new SqlCommand("dbo.usp_ActualizarVehiculo", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;
            AgregarParametros(cmd, vehiculo);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private int EjecutarPorId(string procedimiento, int id)
        {
            using var cn = new SqlConnection(_cadenaConexion);
            using var cmd = new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void AgregarParametros(SqlCommand cmd, Vehiculo vehiculo)
        {
            cmd.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = vehiculo.Placa.Trim().ToUpper();
            cmd.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = vehiculo.Marca.Trim();
            cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = vehiculo.Modelo.Trim();
            cmd.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;
            var precio = cmd.Parameters.Add("@Precio", SqlDbType.Decimal);
            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = vehiculo.Precio;
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = vehiculo.Estado;
        }

        private static Vehiculo MapearVehiculo(SqlDataReader dr)
        {
            return new Vehiculo
            {
                Id = dr.GetInt32(dr.GetOrdinal("Id")),
                Placa = dr.GetString(dr.GetOrdinal("Placa")),
                Marca = dr.GetString(dr.GetOrdinal("Marca")),
                Modelo = dr.GetString(dr.GetOrdinal("Modelo")),
                Anio = dr.GetInt32(dr.GetOrdinal("Anio")),
                Precio = dr.GetDecimal(dr.GetOrdinal("Precio")),
                Estado = dr.GetString(dr.GetOrdinal("Estado"))
            };
        }

        public IActionResult Index(int p = 0)
        {
            ViewBag.Mensaje = TempData["Mensaje"]?.ToString();
            ViewBag.Error = TempData["Error"]?.ToString();
            ViewBag.p = 0;
            ViewBag.paginas = 1;
            try
            {
                var vehiculos = ListarVehiculos();
                int total = vehiculos.Count();
                int paginas = total % FilasPorPagina == 0 ? total / FilasPorPagina : total / FilasPorPagina + 1;
                if (paginas == 0)
                {
                    paginas = 1;
                }
                if (p < 0 || p >= paginas)
                {
                    p = 0;
                }
                ViewBag.p = p;
                ViewBag.paginas = paginas;
                ViewBag.total = total;
                return View(vehiculos.Skip(p * FilasPorPagina).Take(FilasPorPagina));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo cargar el listado: " + ex.Message;
                return View(new List<Vehiculo>());
            }
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Vehiculo { Estado = Vehiculo.Disponible });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Vehiculo vehiculo)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Revise los datos ingresados.";
                return View(vehiculo);
            }
            try
            {
                var id = RegistrarVehiculo(vehiculo);
                if (id == -1)
                {
                    ModelState.AddModelError(nameof(Vehiculo.Placa), "Ya existe un vehículo con esa placa.");
                    return View(vehiculo);
                }
                TempData["Mensaje"] = $"El vehículo {vehiculo.Placa.Trim().ToUpper()} fue registrado correctamente (Id {id}).";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo registrar el vehículo: " + ex.Message;
                return View(vehiculo);
            }
        }

        [HttpGet]
        public IActionResult Editar(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Debe indicar el vehículo a editar.";
                return RedirectToAction(nameof(Index));
            }
            try
            {
                var vehiculo = ObtenerVehiculo(id.Value);
                if (vehiculo == null)
                {
                    TempData["Error"] = "El vehículo indicado no existe.";
                    return RedirectToAction(nameof(Index));
                }
                return View(vehiculo);
            }
            catch (SqlException ex)
            {
                TempData["Error"] = "No se pudo cargar el vehículo: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Vehiculo vehiculo)
        {
            if (vehiculo.Id <= 0)
            {
                TempData["Error"] = "El identificador del vehículo no es válido.";
                return RedirectToAction(nameof(Index));
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Revise los datos ingresados.";
                return View(vehiculo);
            }
            try
            {
                var filas = ActualizarVehiculo(vehiculo);
                if (filas == -1)
                {
                    ModelState.AddModelError(nameof(Vehiculo.Placa), "Ya existe otro vehículo con esa placa.");
                    return View(vehiculo);
                }
                if (filas == 0)
                {
                    TempData["Error"] = "No se encontró el vehículo; no se realizó la actualización.";
                }
                else
                {
                    TempData["Mensaje"] = $"El vehículo {vehiculo.Placa.Trim().ToUpper()} fue actualizado correctamente.";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo actualizar el vehículo: " + ex.Message;
                return View(vehiculo);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id)
        {
            try
            {
                var filas = EjecutarPorId("dbo.usp_EliminarVehiculo", id);
                if (filas == 0)
                {
                    TempData["Error"] = "El vehículo no existe o ya fue eliminado.";
                }
                else
                {
                    TempData["Mensaje"] = "El vehículo fue eliminado correctamente.";
                }
            }
            catch (SqlException ex)
            {
                TempData["Error"] = "No se pudo eliminar el vehículo: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Buscar(string? marca, string? modelo)
        {
            ViewBag.Marca = marca;
            ViewBag.Modelo = modelo;
            ViewBag.Error = TempData["Error"]?.ToString();
            if (string.IsNullOrWhiteSpace(marca) && string.IsNullOrWhiteSpace(modelo))
            {
                return View(new List<Vehiculo>());
            }
            try
            {
                var resultados = BuscarVehiculos((marca ?? string.Empty).Trim(), (modelo ?? string.Empty).Trim()).ToList();
                ViewBag.Mensaje = resultados.Count == 0
                    ? "No se encontraron vehículos con esa marca y modelo."
                    : $"Se encontraron {resultados.Count} vehículo(s).";
                return View(resultados);
            }
            catch (SqlException ex)
            {
                ViewBag.Error = "No se pudo realizar la búsqueda: " + ex.Message;
                return View(new List<Vehiculo>());
            }
        }

        [HttpGet]
        public IActionResult Detalle(int id)
        {
            ViewBag.Mensaje = TempData["Mensaje"]?.ToString();
            ViewBag.Error = TempData["Error"]?.ToString();
            try
            {
                var vehiculo = ObtenerVehiculo(id);
                if (vehiculo == null)
                {
                    TempData["Error"] = "El vehículo indicado no existe.";
                    return RedirectToAction(nameof(Buscar));
                }
                return View(vehiculo);
            }
            catch (SqlException ex)
            {
                TempData["Error"] = "No se pudo cargar el vehículo: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reservar(int id)
        {
            try
            {
                var vehiculo = ObtenerVehiculo(id);
                if (vehiculo == null)
                {
                    TempData["Error"] = "El vehículo indicado no existe.";
                    return RedirectToAction(nameof(Buscar));
                }
                if (vehiculo.Estado != Vehiculo.Disponible)
                {
                    TempData["Error"] = $"No se puede reservar: el vehículo está en estado {vehiculo.Estado}.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                var filas = EjecutarPorId("dbo.usp_ReservarVehiculo", id);
                if (filas == 0)
                {
                    TempData["Error"] = "No se pudo reservar: el vehículo ya no está disponible.";
                }
                else
                {
                    TempData["Mensaje"] = $"El vehículo {vehiculo.Placa} fue reservado correctamente.";
                }
            }
            catch (SqlException ex)
            {
                TempData["Error"] = "No se pudo reservar el vehículo: " + ex.Message;
            }
            return RedirectToAction(nameof(Detalle), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FinalizarReserva(int id)
        {
            try
            {
                var vehiculo = ObtenerVehiculo(id);
                if (vehiculo == null)
                {
                    TempData["Error"] = "El vehículo indicado no existe.";
                    return RedirectToAction(nameof(Buscar));
                }
                if (vehiculo.Estado != Vehiculo.Reservado)
                {
                    TempData["Error"] = "Solo se puede finalizar la reserva de un vehículo en estado Reservado.";
                    return RedirectToAction(nameof(Detalle), new { id });
                }
                var filas = EjecutarPorId("dbo.usp_FinalizarReservaVehiculo", id);
                if (filas == 0)
                {
                    TempData["Error"] = "No se pudo finalizar la reserva: el vehículo ya no está reservado.";
                }
                else
                {
                    TempData["Mensaje"] = $"La reserva del vehículo {vehiculo.Placa} finalizó. Ahora está Disponible.";
                }
            }
            catch (SqlException ex)
            {
                TempData["Error"] = "No se pudo finalizar la reserva: " + ex.Message;
            }
            return RedirectToAction(nameof(Detalle), new { id });
        }
    }
}
