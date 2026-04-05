using CasinoGames.Games.CardGames;
using CasinoGames.Games.Interfaces;
using CasinoGames.Games.Utils;
using System;
using System.Collections.Generic;
using System.Text;
using CasinoGames.Games.Users;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using CasinoGames.Games.Dice;

namespace CasinoGames.Games.Casino
{
    internal class Casino : IGame
    {
        private User CasinoGuest { get; set; }
        private readonly FileSystemSaveLoadService FileSystem = new();
        
        public void Authorithation()
        {
            TextDecor.Caption("Welcome to the West Coast Casino");
            if (FileSystem.CountProfiles == 0) { TextDecor.QuestToUser("Create a new profile");  }
            else 
            { 
                TextDecor.QuestToUser("Select a player profile or create a new one");
                FileSystem.CountProfileFiles(true);
            }
            TextDecor.Tab();
            TextDecor.Comment("(When creating a new profile, use only Latin letters and numbers)");
            string getProfile = GetProfileNameLoop();
            CasinoGuest.ProfileFileDest = Path.Combine(FileSystem.FullPath, getProfile + ".txt");

            if (!FileSystem.TryOpenProfile(getProfile))
            {
                CasinoGuest.Name = GetNewUserNameLoop();
                FileSystem.SaveProfile(CasinoGuest);
            }
            else
            {
                FileSystem.OpenProfile(CasinoGuest);
            }
        }
        public Casino () => CasinoGuest = new User("Not Authrized");  
        
        public static string GetNewUserNameLoop()
        {
            TextDecor.QuestToUser("Input your name:");
            while (true)
            {
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                else
                {
                    Console.Clear();
                    TextDecor.Error("Please, use only latin letters and numbers!");
                }
            }
        }
        public string GetProfileNameLoop()
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && System.Text.RegularExpressions.Regex.IsMatch(input, @"^[a-zA-Z0-9]+$"))
                {
                    string profileName = input.ToLower();
                    return profileName;
                }
                else
                {
                    Console.Clear();
                    TextDecor.Error("Please, use only latin letters and numbers!");
                    if (FileSystem.CountProfiles != 0)
                    {
                        TextDecor.QuestToUser("Select a player profile or create a new one");
                        FileSystem.CountProfileFiles(true);
                    }
                }
            }
        }
        public void Login()
        {
            Authorithation();
            StartGame();
        }
        public void StartGame()
        {
            bool exit = false; 
            while (!exit)
            {
                Console.Clear();
                TextDecor.Caption($"{CasinoGuest.Name}, welcome to the West Coast Casino");
                TextDecor.Caption($"You have {CasinoGuest.AccountBank}$");
                TextDecor.QuestToUser("Choose the game:");
                TextDecor.QuestToUserComment("<[1]> BlackJack\n");
                TextDecor.QuestToUserComment("<[2]> DiceGame\n");
                TextDecor.QuestToUserComment("<[ESC]> Exit\n");

                ConsoleKeyInfo key = Console.ReadKey(true);
                switch (key.Key)
                {
                    case ConsoleKey.D1: case ConsoleKey.NumPad1: StartGame("BlackJack");  break;
                    case ConsoleKey.D2: case ConsoleKey.NumPad2: StartGame("DiceGame"); break;
                    case ConsoleKey.Escape: FileSystem.SaveProfile(CasinoGuest, CasinoGuest.AccountBank); exit = true; break;

                }
                
            }
        }
        public void StartGame( string view)
        {
            switch (view)
            {
                case "BlackJack":
                    Console.Clear();
                    BlackJack BJ = new(52);
                    BJ.placeThePlayerAtTheTable(CasinoGuest);
                    BJ.PlayGame();
                    break;
                case "DiceGame":
                    Console.Clear();
                    DiceGame DG = new(2,1,6);
                    DG.placeThePlayerAtTheTable(CasinoGuest);
                    DG.PlayGame();
                    break;
                default:
                    Console.Clear();
                    TextDecor.Caption("There is no game");
                    break;

            }
        }
    }
}
