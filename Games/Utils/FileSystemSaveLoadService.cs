using CasinoGame.Games.Cards;
using CasinoGames.Games.Interfaces;
using CasinoGames.Games.Users;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CasinoGames.Games.Utils
{
    internal class FileSystemSaveLoadService : ISaveLoadService<string>
    {
        public int CountProfiles { get; set; }
        public string FullPath { get; }
        public FileSystemSaveLoadService() : this ("Profiles") { }
        public FileSystemSaveLoadService(string profilesPath)
        {
            FullPath = Path.Combine(Directory.GetCurrentDirectory(), profilesPath);
            if (!Directory.Exists(FullPath)) Directory.CreateDirectory(FullPath);
            CountProfileFiles();
        }
        public void CountProfileFiles(bool showFiles = false)
        {
            int countFilesInThePath = 0;
            if (!Directory.Exists(FullPath)) Directory.CreateDirectory(FullPath);
            string[] files = Directory.GetFiles(FullPath, "*.txt");
            foreach (string file in files)
            {
                countFilesInThePath++;
                if(showFiles) TextDecor.Files(Path.GetFileNameWithoutExtension(file) + ".txt");
            }
            this.CountProfiles = countFilesInThePath;
            if (showFiles && this.CountProfiles == 0) TextDecor.Files("There are no files with player profiles..");
        }

        public bool TryOpenProfile(string getProfile)
        {
            string fileName = getProfile;
            if (!fileName.EndsWith(".txt")) fileName += ".txt";

            string filePath = Path.Combine(FullPath, fileName);
            return File.Exists(filePath);
        }
        public void OpenProfile (User user)
        {
            string data = LoadData(user.ProfileFileDest);
            string[] lines = data.Split('\n');
            user.Name = lines[0].Split(':')[1].Trim();
            user.AccountBank = int.Parse(lines[1].Split(':')[1].Trim());

        }
        public void SaveProfile(User user, int bank) //Set Only Bank
        {
            string data = $"Name: {user.Name}\nAccountBank: {bank}";
            SaveData(data, user.ProfileFileDest);
        }
        public void SaveProfile (User user) //Set New User Profile
        {
            string data = $"Name: {user.Name}\nAccountBank: {User.AccountBankForNewUser}";
            user.AccountBank = User.AccountBankForNewUser;
            SaveData(data, user.ProfileFileDest);
        }
        public void SaveData(string data, string identifier)
        {
            File.WriteAllText(identifier, data);
        }

        public string LoadData(string identifier)
        {
            return File.ReadAllText(identifier);
        }
    }
}
