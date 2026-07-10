using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SakilaApp.Data;
using SakilaApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace SakilaApp.Controllers
{
    [Authorize]
    public class FilmsController : Controller
    {
        private readonly SakilaContext _context;

        public FilmsController(SakilaContext context)
        {
            _context = context;
        }
        /* public async Task<IActionResult> Index()
         {
             var peliculas = await _context.Films
             .OrderBy(f => f.Title) //Ordenando Alfabeticamente de la A a la Z
             .Take(10) //Limito el resultado a los primeros 10 registros
             .ToListAsync(); //Ejecuto la consulta en PostGreSQL de forma asincronica

             return View(peliculas);
         }*/

        public async Task<IActionResult> Index()
        {
            // Ejercicio 35: Mostrar las 5 películas de categoría Comedy en las que participe un actor cuyo apellido empiece con B.
            // Nota: Cruce de 4 tablas (Film + FilmCategory + Category + FilmActor + Actor)
            var ex35 = await _context.Films
                .Join(_context.FilmCategories, f => f.FilmId, fc => fc.FilmId, (f, fc) => new { f, fc })
                .Join(_context.Categories, t1 => t1.fc.CategoryId, c => c.CategoryId, (t1, c) => new { t1.f, c })
                .Join(_context.FilmActors, t2 => t2.f.FilmId, fa => fa.FilmId, (t2, fa) => new { t2.f, t2.c, fa })
                .Join(_context.Actors, t3 => t3.fa.ActorId, a => a.ActorId, (t3, a) => new { t3.f, t3.c, a })
                .Where(x => x.c.Name == "Comedy" && x.a.LastName.ToUpper().StartsWith("B"))
                .Select(x => x.f)
                .Distinct()
                .Take(5)
                .ToListAsync();
            return View(ex35);
        }

        /*public async Task<IActionResult> Index(string? buscar, int? duracionMinima)
        {
            var consulta = _context.Films.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                consulta = consulta.Where(f => f.Title.Contains(buscar));
            }

            if (duracionMinima.HasValue)
            {
                consulta = consulta.Where(f => f.Length >= duracionMinima.Value);
            }

            var peliculas = await consulta
                .OrderBy(f => f.Title)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.DuracionMinima = duracionMinima;

            return View(peliculas);
        }*/
        /*public async Task<IActionResult> Index(
            string? buscar,
            int? duracionMinima,
            int pagina = 1)
        {
            int tamanioPagina = 10;

            var consulta = _context.Films.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                consulta = consulta.Where(f => f.Title.Contains(buscar));
            }

            if (duracionMinima.HasValue)
            {
                consulta = consulta.Where(f => f.Length >= duracionMinima.Value);
            }

            int totalRegistros = await consulta.CountAsync();

            var peliculas = await consulta
                .OrderBy(f => f.Title)
                .Skip((pagina - 1) * tamanioPagina)
                .Take(tamanioPagina)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.DuracionMinima = duracionMinima;
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)tamanioPagina);

            return View(peliculas);
        }*/

        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
            .OrderBy(f => f.Title) //Ordenando Alfabeticamente de la A a la Z
            .Take(10) //Limito el resultado a los primeros 10 registros
            .ToListAsync(); //Ejecuto la consulta en PostGreSQL de forma asincronica

            return View(peliculas);
        }*/

        //EJERCICIO 1: MOSTRAR LAS 10 PRIMERAS PELICULAS ORDENADAS ALFABETICAMENTE
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
            .OrderBy(f => f.Title) //Ordenando Alfabeticamente de la A a la Z
            .Take(10) //Limito el resultado a los primeros 10 registros
            .ToListAsync(); //Ejecuto la consulta en PostGreSQL de forma asincronica

            return View(peliculas);
        }*/

        //EJERCICIO 1.1 MOSTRAR LAS 15 PRIMERAS PELICULAS ORDENADAS POR SU DURACION DE ALQUILER DE MENOR A MAYOR
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
            .OrderBy(duracion => duracion.RentalDuration)
            .Take(15)
            .ToListAsync();

            return View(peliculas);
        }*/

        //EJERCICIO 2: MOSTRAR LAS 5 PELICULAS MAS LARGAS REGISTRADAS

        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
            .OrderByDescending(Longitud => Longitud.Length)
            .Take(5)
            .ToListAsync();

            return View(peliculas);

        }*/

        //Mostrar 8 peliculas que tengan el costo de reemplazo mas alto de la base de datos.
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
            .OrderByDescending(costo => costo.ReplacementCost) //mayor a menor
            .Take(8)
            .ToListAsync();

            return View(peliculas);

        }*/

        // Mostrar las 10 peliculas cuyo titulo contenga la palabra LOVE

        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
            //Filtra las pelicullas cuyo titulo contenga la palabra "LOVE" (en mayusculas)
            //.Contains("LOVE"): Comprueba si la cadena dada se encuentra en cualquier parte del título
            .Where(f => f.Title.ToUpper().Contains("LOVE")) //f.Title.ToUpper(): Transforma temporalmente el título evaluado a mayúsculas
            .Take(10)
            .ToListAsync();
            return View(peliculas);
        }*/

        //MOSTRAR UN MAXIMO DE 12 PELICULAS CUYA DESCRIPCION CONTENGA LA PALABRA DRAMA

        /*public async Task<IActionResult> Index()
        {
            var películas = await _context.Films
            .Where(d => d.Description.ToUpper().Contains("DRAMA"))
            .Take(12)
            .ToListAsync();

            return View(películas);
        }*/

        // GET: Films
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                // 1. Filtra las películas cuyo título empiece específicamente con la letra "A"
                .Where(f => f.Title.ToUpper().StartsWith("A")) //f.Title.ToUpper().StartsWith("A"): Transforma el título a mayúsculas y verifica si el primer carácter o conjunto de caracteres coincide con el parámetro.
                // 2. Toma las primeras 10 coincidencias
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        }*/

        /* public async Task<IActionResult> Index()
         {
             var peliculas = await _context.Films
                 // 1. Filtra las películas cuyo título empiece específicamente con la letra "A"
                 .Where(f => f.Title.ToUpper().StartsWith("AMERICA")) //f.Title.ToUpper().StartsWith("A"): Transforma el título a mayúsculas y verifica si el primer carácter o conjunto de caracteres coincide con el parámetro.
                 // 2. Toma las primeras 10 coincidencias
                 .Take(10)
                 .ToListAsync();

             return View(peliculas);
         }
         */
        // GET: Films
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                // 1. Filtra las películas cuyo título termine con la letra "N"
                .Where(f => f.Title.ToUpper().EndsWith("N")) //f.Title.ToUpper().EndsWith("N"): De la misma manera que antes, asegura que el título pase a mayúsculas y revisa si el último carácter es una "N".
                // 2. Toma las primeras 10 coincidencias
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        }*/

        // GET: Films
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                // 1. Filtra las películas cuya columna Length (smallint) sea estrictamente mayor a 120
                .Where(f => f.Length > 120)
                // 2. Limita el resultado a las primeras 10 que encuentre
                .Take(10)
                .ToListAsync();

            return View(peliculas);
        }*/

        //Mostrar las 10 películas cuyo costo de reemplazo sea menor a 20 dólares.

        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
            .Where(f => f.ReplacementCost < 20.00m) // 'm' indica que es un valor decimal en C#
            .Take(10)
            .ToListAsync();

            return View(peliculas);
        }*/

        /*Mostrar las 10 películas cuya duración 
        sea mayor a 100 minutos y cuyo costo de reemplazo sea 
        menor a 20 dólares (Operador Y / &&).
        */

        /*public async Task<IActionResult> Index()
       {
           var peliculas = await _context.Films
   .Where(f => f.Length > 100 && f.ReplacementCost < 20.00m) // Ambas condiciones deben cumplirse
   .Take(10)
   .ToListAsync();

           return View(peliculas);
       }*/

        //Mostrar las 10 películas cuyo título contenga LOVE o cuya tarifa de alquiler sea 4.99 (Operador O / ||).
        /*public async Task<IActionResult> Index()
       {
           var peliculas = await _context.Films
   .Where(f => f.Title.ToUpper().Contains("LOVE") || f.RentalRate == 4.99m) // Basta con que se cumpla una
   .Take(10)
   .ToListAsync();

           return View(peliculas);
       }*/
        //Ejercicio 15: Mostrar las 10 películas junto con el nombre de su idioma.
        /* public async Task<IActionResult> Index()
  {
      var peliculas = await _context.Films
          .Include(f => f.Language) // Trae la tabla relacionada automáticamente
          .Take(10)
          .ToListAsync();

      return View(peliculas);
  }*/

        //Enfoque 2: Usando .Join() (Unión Explícita Manual)

        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Join(_context.Languages,                     // 1. ¿Con qué tabla nos unimos?
                    film => film.LanguageId,                  // 2. Llave foránea en la tabla origen (Film)
                    language => language.LanguageId,          // 3. Llave primaria en la tabla destino (Language)
                    (film, language) => new { film, language }) // 4. ¿Qué datos combinamos en memoria temporal?
                .Take(10)
                .Select(x => x.film)                          // 5. Extraemos solo el objeto 'film' para la vista
                .ToListAsync();

            return View(peliculas);
        }*/



        // GET: Films
        /*public async Task<IActionResult> Index()
        {
            var Films = await _context.Films
                .Where(p => p.RentalDuration >= 6) // Filtrar por duración de alquiler mayor o igual a 6, van a salir los que tienen 6 o más días de duración de alquiler
                .OrderByDescending(p => p.RentalDuration)
                .ToListAsync();
            return View(Films);
        }*/

        // GET: Films
        /*public async Task<IActionResult> Index()
        {
        // 1. Preparamos la consulta ordenando por Título (A-Z)
                var Films = await _context.Films
                .OrderBy(p => p.Title)
                .ToListAsync(); // 2. Ejecutamos y convertimos a lista
            return View(Films);
            
        }*/

        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films

            //Unir columnas con inner Join, para mostrar solo las peliculas que tengan un idioma asociado, y ordenarlas por titulo de forma ascendente
                .Join(_context.Languages,
                    film => film.LanguageId, //obtenemos el id del idioma de la pelicula
                    language => language.LanguageId,
                    (film, language) => film)
                .OrderBy(f => f.Title)
                .ToListAsync();

            return View(peliculas);
        }*/

        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Join(_context.FilmCategories,
                    film => film.FilmId,
                    filmCategory => filmCategory.FilmId,
                    (film, filmCategory) => new { film, filmCategory })
                .Join(_context.Categories,
                    temp => temp.filmCategory.CategoryId,
                    category => category.CategoryId,
                    (temp, category) => new { temp.film, category })
                .Where(x => x.category.Name == "Drama")
                .OrderByDescending(x => x.film.Length)
                .Take(10)
                .Select(x => x.film)
                .ToListAsync();

            return View(peliculas);
        }*/
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                .Join(_context.Languages,
                    film => film.LanguageId,
                    language => language.LanguageId,
                    (film, language) => new { film, language })
                .Join(_context.FilmCategories,
                    temp => temp.film.FilmId,
                    filmCategory => filmCategory.FilmId,
                    (temp, filmCategory) => new { temp.film, temp.language, filmCategory })
                .Join(_context.Categories,
                    temp => temp.filmCategory.CategoryId,
                    category => category.CategoryId,
                    (temp, category) => new { temp.film, temp.language, category })
                .Where(x => x.language.Name == "English" && x.category.Name == "Comedy")
                .OrderBy(x => x.film.Title)
                .Select(x => x.film)
                .ToListAsync();

            return View(peliculas);
        }*/

        //Mostrar las películas cuyo idioma sea English y cuyo título empiece con la letra A, ordenadas alfabéticamente por título.

        // GET: Films
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films
                // 1. Unimos Film con Language
                .Join(_context.Languages,
                    film => film.LanguageId,
                    language => language.LanguageId,
                    (film, language) => new { film, language })
                // 2. Filtramos: Idioma debe ser "English" Y el Título debe empezar con "A"
                .Where(x => x.language.Name == "English" && x.film.Title.ToUpper().StartsWith("A"))
                // 3. Ordenamos alfabéticamente por título
                .OrderBy(x => x.film.Title)
                // 4. Proyectamos seleccionando únicamente el objeto film
                .Select(x => x.film)
                .ToListAsync();

            return View(peliculas);
        }*/


        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films

            //Unir columnas con inner Join, para mostrar solo las peliculas que tengan un idioma asociado, y ordenarlas por titulo de forma ascendente
                .Include(f => f.Language) // Carga el idioma asociado a cada película (INNER JOIN implícito)
                .Include(f => f.OriginalLanguage) // Carga el idioma original asociado a cada película (INNER JOIN implícito)
                .OrderBy(f => f.Title)
                .ToListAsync();

            return View(peliculas);
        }*/
        /*public async Task<IActionResult> Index()
        {
            var peliculas = await _context.Films

            //Unir columnas con inner Join, para mostrar solo las peliculas que tengan un idioma asociado, y ordenarlas por titulo de forma ascendente
                .Join(_context.Languages,
                    film => film.LanguageId, //obtenemos el id del idioma de la pelicula
                    language => language.LanguageId,
                    (film, language) => new { film, language }) // Proyectamos a un nuevo tipo anónimo que contiene tanto la película como su idioma
                .Where(x => x.language.Name == "Italian") // Filtrar solo las películas que tienen un idioma asociado (INNER JOIN)
                
                .ToListAsync();

            return View(peliculas);
        }*/




        //Quiero ver las pelicular que tengan una duracion entre hora y media a dos horas, entonces hago un filtro entre 90 y 120 minutos

        // GET: Films
        /*public async Task<IActionResult> Index()
        {
            var Films = await _context.Films
                .Where(p => p.Length >= 90 && p.Length <= 120) // Filtrar por duración entre 90 y 120 minutos
                .OrderBy(p => p.Length)
                .ToListAsync();
            return View(Films);
        }*/

        //Quiero ver las peliculas que sean de drama, que en su descripcion tenga drama, entonces hago un filtro con el metodo contains


        // GET: Films
        // MODIFICACIÓN: Se rediseñó el Index activo para recibir filtros interactivos.
        // Implementa: Where (filtrar por título, descripción, duración), OrderBy/OrderByDescending (ordenación),
        // y Take (límite de registros), resolviendo las consultas LINQ obligatorias de la práctica.
        /* public async Task<IActionResult> Index(string titleQuery, string descQuery, int? minLength, string orderBy, string sortDirection, int? limit)
         {
             var filmsQuery = _context.Films
                 .Include(f => f.Language)
                 .AsQueryable();

             // 1. Filtrar registros por condición (Where y Contains / ILike)
             if (!string.IsNullOrEmpty(titleQuery))
             {
                 // Filtrado con Contains en C# (LINQ a nivel de servidor)
                 filmsQuery = filmsQuery.Where(f => f.Title.ToLower().Contains(titleQuery.ToLower()));
             }

             if (!string.IsNullOrEmpty(descQuery))
             {
                 // Filtrado con ILike (específico de PostgreSQL para búsquedas insensibles a mayúsculas/minúsculas)
                 string wildcardDesc = $"%{descQuery}%";
                 filmsQuery = filmsQuery.Where(f => EF.Functions.ILike(f.Description ?? "", wildcardDesc));
             }

             if (minLength.HasValue)
             {
                 // Filtrado numérico simple (Where con condición matemática)
                 filmsQuery = filmsQuery.Where(f => f.Length > minLength.Value);
             }

             // 2. Ordenar registros (OrderBy y OrderByDescending)
             bool isDesc = !string.IsNullOrEmpty(sortDirection) && sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase);

             if (!string.IsNullOrEmpty(orderBy))
             {
                 if (orderBy.Equals("Length", StringComparison.OrdinalIgnoreCase))
                 {
                     filmsQuery = isDesc ? filmsQuery.OrderByDescending(f => f.Length) : filmsQuery.OrderBy(f => f.Length);
                 }
                 else if (orderBy.Equals("RentalRate", StringComparison.OrdinalIgnoreCase))
                 {
                     filmsQuery = isDesc ? filmsQuery.OrderByDescending(f => f.RentalRate) : filmsQuery.OrderBy(f => f.RentalRate);
                 }
                 else
                 {
                     filmsQuery = isDesc ? filmsQuery.OrderByDescending(f => f.Title) : filmsQuery.OrderBy(f => f.Title);
                 }
             }
             else
             {
                 // Ordenación ascendente por defecto
                 filmsQuery = filmsQuery.OrderBy(f => f.Title);
             }

             // 3. Mostrar una cantidad limitada de resultados (Take)
             int finalLimit = limit ?? 20; // Por defecto limitamos a 20 para hacer ágil la carga visual
             filmsQuery = filmsQuery.Take(finalLimit);

             // Almacenar filtros actuales en ViewData para conservarlos en el formulario
             ViewData["CurrentTitleQuery"] = titleQuery;
             ViewData["CurrentDescQuery"] = descQuery;
             ViewData["CurrentMinLength"] = minLength;
             ViewData["CurrentOrderBy"] = orderBy;
             ViewData["CurrentSortDirection"] = sortDirection;
             ViewData["CurrentLimit"] = finalLimit;

             // Retornar el resultado de la consulta ejecutada a PostgreSQL
             return View(await filmsQuery.ToListAsync());
         }*/

        // GET: Films/Details/5
        [Authorize(Roles = "Administrador")]

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Films
                .Include(f => f.Language)
                .Include(f => f.OriginalLanguage)
                .FirstOrDefaultAsync(m => m.FilmId == id);
            if (film == null)
            {
                return NotFound();
            }

            return View(film);
        }

        // GET: Films/Create
        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId");
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId");
            return View();
        }

        // POST: Films/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FilmId,Title,Description,ReleaseYear,LanguageId,OriginalLanguageId,RentalDuration,RentalRate,Length,ReplacementCost,LastUpdate,SpecialFeatures,Fulltext")] Film film)
        {
            if (ModelState.IsValid)
            {
                _context.Add(film);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        // GET: Films/Edit/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Films.FindAsync(id);
            if (film == null)
            {
                return NotFound();
            }
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        // POST: Films/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FilmId,Title,Description,ReleaseYear,LanguageId,OriginalLanguageId,RentalDuration,RentalRate,Length,ReplacementCost,LastUpdate,SpecialFeatures,Fulltext")] Film film)
        {
            if (id != film.FilmId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(film);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FilmExists(film.FilmId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["LanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.LanguageId);
            ViewData["OriginalLanguageId"] = new SelectList(_context.Languages, "LanguageId", "LanguageId", film.OriginalLanguageId);
            return View(film);
        }

        // GET: Films/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var film = await _context.Films
                .Include(f => f.Language)
                .Include(f => f.OriginalLanguage)
                .FirstOrDefaultAsync(m => m.FilmId == id);
            if (film == null)
            {
                return NotFound();
            }

            return View(film);
        }

        // POST: Films/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var film = await _context.Films.FindAsync(id);
            if (film != null)
            {
                _context.Films.Remove(film);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FilmExists(int id)
        {
            return _context.Films.Any(e => e.FilmId == id);
        }
    }
}
