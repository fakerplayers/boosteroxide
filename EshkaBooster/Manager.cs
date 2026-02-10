using BepInEx.Unity.IL2CPP.Utils.Collections;
using EshkaBooster.Utils;
using Rust;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using Il2CppSystem;
using Object = Il2CppSystem.Object;

namespace EshkaBooster
{
    public class Manager : MonoBehaviour
    {
        private bool isOpen = false;
        private bool isbind = false;
        
        // Переменные для управления вкладками
        private enum MenuTab
        {
            Main,
            Optimization,
            Crosshairs,
            Binds,
            Settings
        }
        
        private MenuTab currentTab = MenuTab.Main;

        public Manager()
        {
        }

        private IEnumerator GC_Cleaning()
        {
            while (true)
            {
                if (Globals.CleanGC)
                    Rust.GC.Collect();

                yield return new WaitForSeconds(30 * 60);
            }
        }
      
        private void OnGUI()
        {
            Notifier.Render();
            if (this.isOpen)
            {
                switch (currentTab)
                {
                    case MenuTab.Main:
                        DrawMainMenu();
                        break;
                    case MenuTab.Optimization:
                        DrawOptimizationMenu();
                        break;
                    case MenuTab.Crosshairs:
                        DrawCrosshairsMenu();
                        break;
                    case MenuTab.Binds:
                        DrawBindsMenu();
                        break;
                    case MenuTab.Settings:
                        DrawSettingsMenu();
                        break;
                }
            }            
        }

        private void DrawMainMenu()
        {
            UI.BeginWindow(200f, 100f, 400f, 300f);
            UI.Title("DRAGORUST", Color.white);
            
            // Четыре плашки на всю ширину (уже по высоте)
            float buttonY = 80f;
            
            // Кнопка Оптимизация
            if (DrawMenuButton(20f, buttonY, 360f, 42f, "Оптимизация", "Настройки для повышения FPS"))
            {
                currentTab = MenuTab.Optimization;
            }
            
            // Кнопка Прицелы
            if (DrawMenuButton(20f, buttonY + 52f, 360f, 42f, "Прицелы", "В разработке"))
            {
                currentTab = MenuTab.Crosshairs;
            }
            
            // Кнопка Бинды
            if (DrawMenuButton(20f, buttonY + 104f, 360f, 42f, "Бинды", "В разработке"))
            {
                currentTab = MenuTab.Binds;
            }
            
            // Кнопка Настройки
            if (DrawMenuButton(20f, buttonY + 156f, 360f, 42f, "Настройки", "В разработке"))
            {
                currentTab = MenuTab.Settings;
            }
            
            UI.EndWindow();
        }

        private bool DrawMenuButton(float x, float y, float w, float h, string title, string description)
        {
            // Более светлый фон для кнопок
            Render.Rectangle(x, y, w, h, new Color32(40, 40, 50, 255), 8f);
            Render.String(x + 15f, y + 10f, title, Color.white, 14, FontStyle.Bold);
            Render.String(x + 15f, y + 28f, description, Color.gray, 11, FontStyle.Normal);
            
            return GUI.Button(new Rect(x, y, w, h), "", Render.None());
        }

        private void DrawOptimizationMenu()
        {
            UI.BeginWindow(200f, 100f, 400f, 450f);
            
            // Кнопка назад слева от названия
            if (DrawBackButton())
            {
                currentTab = MenuTab.Main;
            }
            
            UI.Title("DRAGORUST", Color.white);
            
            UI.BeginCategory("Оптимизация", "Раздел отвечающий за основной буст вашего FPS\nблагодаря отключениям ненужных функций", 210f);
            UI.Toggle("Тени", "Отключает тени в игре", ref Globals.NoShadows);
            UI.Toggle("Трава", "Полностью убирает траву", ref Globals.NoGrass);
            UI.Toggle("Очистка оперативной памяти", "Очищает оп.память с интервалом 30 мин", ref Globals.CleanGC);
            UI.EndCategory();
            UI.EndWindow();
        }

        private void DrawCrosshairsMenu()
        {
            UI.BeginWindow(200f, 100f, 400f, 250f);
            
            // Кнопка назад слева от названия
            if (DrawBackButton())
            {
                currentTab = MenuTab.Main;
            }
            
            UI.Title("DRAGORUST", Color.white);
            
            Render.String(100f, 150f, 200f, 100f, "В разработке", Color.white, 18, TextAnchor.MiddleCenter, FontStyle.Bold);
            
            UI.EndWindow();
        }

        private void DrawBindsMenu()
        {
            UI.BeginWindow(200f, 100f, 400f, 250f);
            
            // Кнопка назад слева от названия
            if (DrawBackButton())
            {
                currentTab = MenuTab.Main;
            }
            
            UI.Title("DRAGORUST", Color.white);
            
            Render.String(100f, 150f, 200f, 100f, "В разработке", Color.white, 18, TextAnchor.MiddleCenter, FontStyle.Bold);
            
            UI.EndWindow();
        }

        private void DrawSettingsMenu()
        {
            UI.BeginWindow(200f, 100f, 400f, 250f);
            
            // Кнопка назад слева от названия
            if (DrawBackButton())
            {
                currentTab = MenuTab.Main;
            }
            
            UI.Title("DRAGORUST", Color.white);
            
            Render.String(100f, 150f, 200f, 100f, "В разработке", Color.white, 18, TextAnchor.MiddleCenter, FontStyle.Bold);
            
            UI.EndWindow();
        }

        private bool DrawBackButton()
        {
            // Кнопка слева от названия на одной линии (y=15 - на уровне заголовка)
            Render.Rectangle(10f, 15f, 70f, 30f, new Color32(50, 50, 60, 255), 6f);
            Render.String(10f, 15f, 70f, 30f, "← Назад", Color.white, 11, TextAnchor.MiddleCenter, FontStyle.Normal);
            return GUI.Button(new Rect(10f, 15f, 70f, 30f), "", Render.None());
        }

        private void Start()
        {
            // Убрано уведомление о загрузке
            base.StartCoroutine(this.GC_Cleaning().WrapToIl2Cpp());
        }

        private void Update()
        {
            if (Input.GetKeyUp(KeyCode.Insert))
            {
                this.isOpen = !this.isOpen;
                if (this.isOpen)
                {
                    currentTab = MenuTab.Main; // При открытии всегда показываем главное меню
                }
            }           
        }
    }
}