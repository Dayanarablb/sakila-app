using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Data;
using SakilaApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace SakilaApp.Controllers
{
    // MODIFICACIÓN: Nuevo controlador para ejecutar y demostrar los 5 retos de consulta LINQ seleccionados.
    // Cada consulta se ejecuta y se pasa a la vista de manera interactiva con parámetros de entrada.
    [Authorize(Roles="Administrator")]
    public class QueriesController : Controller
    {
        private readonly SakilaContext _context;

        public QueriesController(SakilaContext context)
        {
            _context = context;
        }

        // GET: Queries
        public async Task<IActionResult> Index(int? activeChallenge, string searchWord, decimal? rateThreshold, decimal? maxRentalRate)
        {
            // Reto por defecto es el Reto 1
            int challengeId = activeChallenge ?? 1;
            
            // Inicializar listas vacías para cada modelo
            List<Film> filmResults = new List<Film>();
            int totalResultsCount = 0;

            // Conservar parámetros en el ViewData
            ViewData["ActiveChallenge"] = challengeId;
            ViewData["SearchWord"] = searchWord ?? "love";
            ViewData["RateThreshold"] = rateThreshold ?? 2.99m;
            ViewData["MaxRentalRate"] = maxRentalRate ?? 3.00m;

            switch (challengeId)
            {
                case 1:
                    // Reto 1: Mostrar las películas cuya duración esté entre 90 y 120 minutos.
                    // LINQ: Where con rango numérico y OrderBy
                    var query1 = _context.Films
                        .Where(f => f.Length >= 90 && f.Length <= 120)
                        .OrderBy(f => f.Length);
                    
                    totalResultsCount = await query1.CountAsync();
                    filmResults = await query1.Take(20).ToListAsync(); // Limitamos a 20 para visualización rápida
                    break;

                case 2:
                    // Reto 2: Mostrar las 10 películas más largas.
                    // LINQ: OrderByDescending y Take(10)
                    var query2 = _context.Films
                        .OrderByDescending(f => f.Length);
                    
                    totalResultsCount = 10;
                    filmResults = await query2.Take(10).ToListAsync();
                    break;

                case 3:
                    // Reto 3: Mostrar películas cuyo título contenga una palabra ingresada.
                    // LINQ: Where y ILike (insensible a mayúsculas/minúsculas)
                    string search = searchWord ?? "love";
                    var query3 = _context.Films
                        .Where(f => EF.Functions.ILike(f.Title, $"%{search}%"));
                    
                    totalResultsCount = await query3.CountAsync();
                    filmResults = await query3.Take(20).ToListAsync();
                    break;

                case 13:
                    // Reto 13: Mostrar películas con costo de alquiler mayor a un valor determinado.
                    // LINQ: Where con comparación decimal
                    decimal rate = rateThreshold ?? 2.99m;
                    var query4 = _context.Films
                        .Where(f => f.RentalRate > rate)
                        .OrderBy(f => f.RentalRate);

                    totalResultsCount = await query4.CountAsync();
                    filmResults = await query4.Take(20).ToListAsync();
                    break;

                case 14:
                    // Reto 14: Mostrar películas con duración mayor a 100 minutos y costo de alquiler menor a un valor determinado.
                    // LINQ: Where con condiciones combinadas (&&)
                    decimal maxRate = maxRentalRate ?? 3.00m;
                    var query5 = _context.Films
                        .Where(f => f.Length > 100 && f.RentalRate < maxRate);

                    totalResultsCount = await query5.CountAsync();
                    filmResults = await query5.Take(20).ToListAsync();
                    break;
            }

            ViewData["TotalCount"] = totalResultsCount;
            return View(filmResults);
        }
    }
}
