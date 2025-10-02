using cu.ViewModels.Core.Repositories;
using cu.ViewModels.Lesvoorbeeld.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Wba.Oefening.Games.Core;

namespace cu.ViewModels.Lesvoorbeeld.Controllers
{
    public class GamesController : Controller
    {
        //simulates a database connection = MockData
        private readonly GameRepository _gamesRepository;

        public GamesController()
        {
            _gamesRepository = new GameRepository();
        }
        public IActionResult Index()
        {
            //show a list of Games:
            //get the games from the gamerepository
            var games = _gamesRepository.GetGames();
            //declare a viewmodel using collection initialzer
            //and linq Select
            var gamesIndexViewModel = new GamesIndexViewModel 
            {
                //use linq select to transform/project
                Games = games.Select(g => new
                BaseViewModel
                { 
                    Id = g.Id,
                    Value = g.Title
                }).ToList()
            };
            //1 declare a viewmodel
            //var gamesIndexViewModel = new GamesIndexViewModel();

            //get the data
            //var games = _gamesRepository.GetGames();
            //put in the viewmodel
            //foreach(var game in games)
            //{
            //    gamesIndexViewModel.Games.Add(
            //        new BaseViewModel 
            //        {
            //            Id = game.Id,
            //            Value = game.Title
            //        }
            //        );
            //}
            //pass to the view
            return View(gamesIndexViewModel);
        }
        public IActionResult Detail(int id)
        {
            //show info for a game based on id
            //get the game
            var game = _gamesRepository
                .GetGames()
                .FirstOrDefault(g => g.Id == id);//filter for id
            //check if null
            if(game == null)
            {
                return NotFound();
            }
            //declare viewmodel
            //shorter with object initialization
            //var gamesDetailViewModel
            //    = new GamesDetailViewModel();
            var gamesDetailViewModel = new GamesDetailViewModel
            {
                Title = game.Title,
                Developer = game.Developer.Name,
                Rating = game.Rating ?? 0
            };
                        
                
            //put in the viewmodel
            //gamesDetailViewModel.Title = game.Title;
            //gamesDetailViewModel.Developer = game.Developer.Name;
            //gamesDetailViewModel.Rating = game.Rating ?? 0;
            //pass to view
            return View(gamesDetailViewModel);
        }
    }
}
