using BepInEx.Configuration;
using System;
using UnityEngine;

namespace EshkaBooster
{
    public class Globals
    {
        public static bool NoShadows;

        public static bool NoGrass;

        public static bool CleanGC;

        // Прицелы
        public static bool CrosshairsEnabled;
        public static bool CrosshairCross;
        public static bool CrosshairPlus;
        public static bool CrosshairCustom;

        // Бинды
        public static KeyCode KitKey = KeyCode.None;
        public static KeyCode TopKey = KeyCode.None;
        public static KeyCode ReportKey = KeyCode.None;
        public static KeyCode ClanKey = KeyCode.None;
        public static KeyCode CtopKey = KeyCode.None;
        public static KeyCode Custom1Key = KeyCode.None;
        
        public static string Custom1Command = "";
        
        public static bool IsWaitingForKey = false;
        public static string WaitingForKeyBind = "";
        
        // Для редактирования кастомной команды
        public static bool IsEditingCommand = false;
        public static string EditingCommandId = "";
        public static bool CommandLimitWarningShown = false;

        // Настройки
        public static KeyCode MenuKey = KeyCode.Insert;
        public static bool IsWaitingForMenuKey = false;
        public static bool LightTheme = false; // false = темная тема, true = светлая тема
        
        // Константы
        public const string Version = "1.0.0";
        public const string Author = "fakerplayers";

        

        public Globals()
        {
        }
    }
}