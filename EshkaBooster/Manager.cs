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
        private bool showResetConfirmation = false; // Для диалога подтверждения
        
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
            if (DrawMenuButton(20f, buttonY + 52f, 360f, 42f, "Прицелы", "Кастомные прицелы для точности"))
            {
                currentTab = MenuTab.Crosshairs;
            }
            
            // Кнопка Бинды
            if (DrawMenuButton(20f, buttonY + 104f, 360f, 42f, "Бинды", "Настройка горячих клавиш"))
            {
                currentTab = MenuTab.Binds;
            }
            
            // Кнопка Настройки
            if (DrawMenuButton(20f, buttonY + 156f, 360f, 42f, "Настройки", "Общие параметры бустера"))
            {
                currentTab = MenuTab.Settings;
            }
            
            UI.EndWindow();
        }

        private bool DrawMenuButton(float x, float y, float w, float h, string title, string description)
        {
            // Еще более светлый фон для кнопок
            Render.Rectangle(x, y, w, h, new Color32(55, 55, 65, 255), 8f);
            
            // Рисуем иконку слева
            DrawMenuIcon(x + 15f, y + h / 2f - 10f, title);
            
            // Текст со сдвигом вправо для иконки, выровнен по центру вертикально
            float textY = y + (h - 32f) / 2f; // Центрируем текст по вертикали
            
            // Свечение для заголовка (тень)
            Render.String(x + 51f, textY + 1f, title, new Color(0.3f, 0.3f, 0.4f, 0.5f), 14, FontStyle.Bold);
            Render.String(x + 50f, textY, title, Color.white, 14, FontStyle.Bold);
            
            // Свечение для описания
            Render.String(x + 51f, textY + 19f, description, new Color(0.3f, 0.3f, 0.4f, 0.4f), 11, FontStyle.Normal);
            Render.String(x + 50f, textY + 18f, description, new Color(0.9f, 0.9f, 0.9f), 11, FontStyle.Normal);
            
            return GUI.Button(new Rect(x, y, w, h), "", Render.None());
        }

        private void DrawMenuIcon(float x, float y, string category)
        {
            float iconSize = 20f;
            
            switch (category)
            {
                case "Оптимизация":
                    // Иконка FPS
                    Render.String(x, y, "FPS", new Color(0.5f, 1f, 0.5f), 12, FontStyle.Bold);
                    break;
                    
                case "Прицелы":
                    // Иконка прицела (крестик)
                    Render.Rectangle(x + 9f, y + 2f, 2f, 16f, Color.white, 0f);
                    Render.Rectangle(x + 2f, y + 9f, 16f, 2f, Color.white, 0f);
                    break;
                    
                case "Бинды":
                    // Иконка Ctrl (текст в рамке)
                    Render.Rectangle(x, y, iconSize, iconSize, new Color32(60, 60, 70, 255), 3f);
                    Render.String(x - 2f, y - 1f, iconSize + 4f, iconSize + 2f, "Ctrl", Color.white, 10, TextAnchor.MiddleCenter, FontStyle.Bold);
                    break;
                    
                case "Настройки":
                    // Иконка три горизонтальные линии (гамбургер меню)
                    Render.Rectangle(x + 2f, y + 4f, 16f, 2.5f, Color.white, 0f);
                    Render.Rectangle(x + 2f, y + 9f, 16f, 2.5f, Color.white, 0f);
                    Render.Rectangle(x + 2f, y + 14f, 16f, 2.5f, Color.white, 0f);
                    break;
            }
        }

        private void DrawOptimizationMenu()
        {
            UI.BeginWindow(200f, 100f, 400f, 380f);
            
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
            UI.BeginWindow(200f, 100f, 400f, 340f); // Уменьшили высоту с 380 до 340
            
            // Кнопка назад слева от названия
            if (DrawBackButton())
            {
                currentTab = MenuTab.Main;
            }
            
            UI.Title("DRAGORUST", Color.white);
            
            UI.BeginCategory("Прицелы", "Настройка кастомных прицелов для улучшения точности", 200f); // Уменьшили высоту с 240 до 200
            
            // Главный чекбокс включения прицелов
            UI.Toggle("Прицелы", "Включить/выключить кастомные прицелы", ref Globals.CrosshairsEnabled);
            
            // Маленькие чекбоксы для выбора типа прицела (активны только если прицелы включены)
            if (Globals.CrosshairsEnabled)
            {
                // Определяем, какой прицел выбран
                bool anyCrosshairSelected = Globals.CrosshairCross || Globals.CrosshairPlus || Globals.CrosshairCustom;
                
                // Прицел крестик - доступен если не выбран другой прицел или выбран он сам
                bool crossEnabled = !anyCrosshairSelected || Globals.CrosshairCross;
                bool crossChanged = UI.SmallToggleWithReturn("Прицел крестик", ref Globals.CrosshairCross, crossEnabled);
                if (crossChanged && Globals.CrosshairCross)
                {
                    // Выключаем другие прицелы
                    Globals.CrosshairPlus = false;
                    Globals.CrosshairCustom = false;
                }
                
                // Прицел плюсик - доступен если не выбран другой прицел или выбран он сам
                bool plusEnabled = !anyCrosshairSelected || Globals.CrosshairPlus;
                bool plusChanged = UI.SmallToggleWithReturn("Прицел плюсик", ref Globals.CrosshairPlus, plusEnabled);
                if (plusChanged && Globals.CrosshairPlus)
                {
                    // Выключаем другие прицелы
                    Globals.CrosshairCross = false;
                    Globals.CrosshairCustom = false;
                }
                
                // Прицел кастом - доступен если не выбран другой прицел или выбран он сам
                bool customEnabled = !anyCrosshairSelected || Globals.CrosshairCustom;
                bool customChanged = UI.SmallToggleWithReturn("Прицел кастом", ref Globals.CrosshairCustom, customEnabled);
                if (customChanged && Globals.CrosshairCustom)
                {
                    // Выключаем другие прицелы
                    Globals.CrosshairCross = false;
                    Globals.CrosshairPlus = false;
                }
            }
            else
            {
                // Показываем неактивные чекбоксы
                bool dummy1 = false, dummy2 = false, dummy3 = false;
                UI.SmallToggleWithReturn("Прицел крестик", ref dummy1, false);
                UI.SmallToggleWithReturn("Прицел плюсик", ref dummy2, false);
                UI.SmallToggleWithReturn("Прицел кастом", ref dummy3, false);
            }
            
            UI.EndCategory();
            UI.EndWindow();
        }

        private void DrawBindsMenu()
        {
            UI.BeginWindow(200f, 100f, 450f, 420f); // Увеличили ширину с 400 до 450
            
            // Кнопка назад слева от названия
            if (DrawBackButton())
            {
                currentTab = MenuTab.Main;
            }
            
            UI.Title("DRAGORUST", Color.white);
            
            UI.BeginCategory("Бинды", "Настройка горячих клавиш для команд", 260f);
            
            // Стандартные бинды (компактнее)
            DrawBindButton("/kit", ref Globals.KitKey, "kit");
            DrawBindButton("/top", ref Globals.TopKey, "top");
            DrawBindButton("/report", ref Globals.ReportKey, "report");
            DrawBindButton("/clan", ref Globals.ClanKey, "clan");
            DrawBindButton("/ctop", ref Globals.CtopKey, "ctop");
            
            // Один кастомный бинд с полем ввода
            DrawCustomBindButton("Кастом", ref Globals.Custom1Key, ref Globals.Custom1Command, "custom1");
            
            UI.EndCategory();
            UI.EndWindow();
        }

        private void DrawSettingsMenu()
        {
            UI.BeginWindow(200f, 100f, 450f, 360f); // Увеличили высоту для места под версию
            
            // Кнопка назад слева от названия
            if (DrawBackButton())
            {
                currentTab = MenuTab.Main;
            }
            
            UI.Title("DRAGORUST", Color.white);
            
            UI.BeginCategory("Настройки", "Общие параметры и персонализация", 210f); // Увеличили высоту категории
            
            // Переключение темы
            UI.Toggle("Светлая тема", "Переключить на светлую цветовую схему", ref Globals.LightTheme);
            
            // Настройка клавиши открытия меню
            DrawMenuKeyBind();
            
            // Кнопка сброса настроек
            DrawResetButton();
            
            UI.EndCategory();
            
            // Информация о версии и авторе в нижнем углу (вне категории)
            DrawVersionInfo();
            
            UI.EndWindow();
            
            // Диалог подтверждения сброса (поверх всего)
            if (showResetConfirmation)
            {
                DrawResetConfirmationDialog();
            }
        }

        private void DrawMenuKeyBind()
        {
            float itemWidth = 410f; // Ширина элемента для симметрии
            Render.Rectangle(10f, UI.CurrentCategoryItemOffsetY, itemWidth, 32f, UI.Theme.ItemBg, 4f);
            
            // Текст слева со свечением
            Render.String(21f, UI.CurrentCategoryItemOffsetY + 10f, "Клавиша меню", UI.Theme.TextShadow, 12, FontStyle.Bold);
            Render.String(20f, UI.CurrentCategoryItemOffsetY + 9f, "Клавиша меню", UI.Theme.TextPrimary, 12, FontStyle.Bold);
            
            // Кнопка для назначения клавиши справа
            float buttonX = itemWidth - 80f; // Симметрично справа
            float buttonY = UI.CurrentCategoryItemOffsetY + 6f;
            string keyText = Globals.MenuKey.ToString();
            
            bool isWaiting = Globals.IsWaitingForMenuKey;
            Color32 buttonColor = isWaiting ? new Color32(100, 50, 150, 255) : new Color32(70, 70, 80, 255);
            
            Render.Rectangle(buttonX, buttonY, 70f, 20f, buttonColor, 3f);
            Render.String(buttonX, buttonY, 70f, 20f, keyText, Color.white, 10, TextAnchor.MiddleCenter, FontStyle.Normal);
            
            if (GUI.Button(new Rect(buttonX, buttonY, 70f, 20f), "", Render.None()))
            {
                Globals.IsWaitingForMenuKey = true;
            }
            
            UI.CurrentCategoryItemOffsetY += 36f;
        }

        private void DrawResetButton()
        {
            float buttonWidth = 410f; // Симметричная ширина
            float buttonHeight = 35f;
            float buttonX = 10f;
            float buttonY = UI.CurrentCategoryItemOffsetY;
            
            // Красноватый фон для кнопки сброса
            Render.Rectangle(buttonX, buttonY, buttonWidth, buttonHeight, new Color32(80, 40, 40, 255), 6f);
            
            // Текст по центру со свечением
            string text = "Сбросить все настройки";
            Render.String(buttonX + 1f, buttonY + (buttonHeight / 2f) - 6f, buttonWidth, buttonHeight, text, new Color(0.3f, 0.1f, 0.1f, 0.5f), 12, TextAnchor.MiddleCenter, FontStyle.Bold);
            Render.String(buttonX, buttonY + (buttonHeight / 2f) - 7f, buttonWidth, buttonHeight, text, new Color(1f, 0.7f, 0.7f), 12, TextAnchor.MiddleCenter, FontStyle.Bold);
            
            if (GUI.Button(new Rect(buttonX, buttonY, buttonWidth, buttonHeight), "", Render.None()))
            {
                showResetConfirmation = true;
            }
            
            UI.CurrentCategoryItemOffsetY += buttonHeight + 5f;
        }

        private void DrawResetConfirmationDialog()
        {
            // Затемнение фона на весь экран
            GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height), "", Render.None());
            Render.Rectangle(0f, 0f, Screen.width, Screen.height, new Color(0f, 0f, 0f, 0.7f), 0f);
            
            // Диалоговое окно по центру экрана
            float dialogWidth = 400f;
            float dialogHeight = 160f;
            float dialogX = (Screen.width - dialogWidth) / 2f;
            float dialogY = (Screen.height - dialogHeight) / 2f;
            
            // Фон диалога
            Render.Rectangle(dialogX, dialogY, dialogWidth, dialogHeight, new Color32(30, 30, 38, 255), 10f);
            
            // Заголовок
            Render.String(dialogX + 1f, dialogY + 21f, dialogWidth, 30f, "Подтверждение", new Color(0.3f, 0.3f, 0.4f, 0.5f), 16, TextAnchor.MiddleCenter, FontStyle.Bold);
            Render.String(dialogX, dialogY + 20f, dialogWidth, 30f, "Подтверждение", Color.white, 16, TextAnchor.MiddleCenter, FontStyle.Bold);
            
            // Текст вопроса
            string question = "Сбросить все настройки?";
            Render.String(dialogX, dialogY + 65f, dialogWidth, 30f, question, new Color(0.9f, 0.9f, 0.9f), 13, TextAnchor.MiddleCenter, FontStyle.Normal);
            
            // Кнопки Да и Нет
            float buttonWidth = 160f;
            float buttonHeight = 40f;
            float buttonY = dialogY + 105f;
            float spacing = 20f;
            float totalButtonsWidth = buttonWidth * 2 + spacing;
            float buttonsStartX = dialogX + (dialogWidth - totalButtonsWidth) / 2f;
            
            // Кнопка ДА (зеленоватая)
            float yesButtonX = buttonsStartX;
            Render.Rectangle(yesButtonX, buttonY, buttonWidth, buttonHeight, new Color32(40, 80, 40, 255), 6f);
            Render.String(yesButtonX + 1f, buttonY + 1f, buttonWidth, buttonHeight, "Да", new Color(0.1f, 0.3f, 0.1f, 0.5f), 14, TextAnchor.MiddleCenter, FontStyle.Bold);
            Render.String(yesButtonX, buttonY, buttonWidth, buttonHeight, "Да", new Color(0.7f, 1f, 0.7f), 14, TextAnchor.MiddleCenter, FontStyle.Bold);
            
            if (GUI.Button(new Rect(yesButtonX, buttonY, buttonWidth, buttonHeight), "", Render.None()))
            {
                ResetAllSettings();
                showResetConfirmation = false;
                Notifier.Add("Настройки сброшены!", 2f);
            }
            
            // Кнопка НЕТ (красноватая)
            float noButtonX = buttonsStartX + buttonWidth + spacing;
            Render.Rectangle(noButtonX, buttonY, buttonWidth, buttonHeight, new Color32(80, 40, 40, 255), 6f);
            Render.String(noButtonX + 1f, buttonY + 1f, buttonWidth, buttonHeight, "Нет", new Color(0.3f, 0.1f, 0.1f, 0.5f), 14, TextAnchor.MiddleCenter, FontStyle.Bold);
            Render.String(noButtonX, buttonY, buttonWidth, buttonHeight, "Нет", new Color(1f, 0.7f, 0.7f), 14, TextAnchor.MiddleCenter, FontStyle.Bold);
            
            if (GUI.Button(new Rect(noButtonX, buttonY, buttonWidth, buttonHeight), "", Render.None()))
            {
                showResetConfirmation = false;
            }
        }

        private void DrawVersionInfo()
        {
            // Позиция в нижнем углу окна (абсолютные координаты относительно окна)
            float x = 15f;
            float y = 325f; // Ниже категории
            
            // Версия слева
            string versionText = "v" + Globals.Version;
            Render.String(x + 1f, y + 1f, versionText, new Color(0.3f, 0.3f, 0.4f, 0.3f), 9, FontStyle.Normal);
            Render.String(x, y, versionText, new Color(0.6f, 0.6f, 0.6f), 9, FontStyle.Normal);
            
            // Автор справа
            string authorText = "by " + Globals.Author;
            float authorWidth = 150f;
            float authorX = 450f - authorWidth - 15f;
            Render.String(authorX + 1f, y + 1f, authorWidth, 20f, authorText, new Color(0.3f, 0.3f, 0.4f, 0.3f), 9, TextAnchor.MiddleRight, FontStyle.Italic);
            Render.String(authorX, y, authorWidth, 20f, authorText, new Color(0.6f, 0.6f, 0.6f), 9, TextAnchor.MiddleRight, FontStyle.Italic);
        }

        private void ResetAllSettings()
        {
            // Сброс оптимизации
            Globals.NoShadows = false;
            Globals.NoGrass = false;
            Globals.CleanGC = false;
            
            // Сброс прицелов
            Globals.CrosshairsEnabled = false;
            Globals.CrosshairCross = false;
            Globals.CrosshairPlus = false;
            Globals.CrosshairCustom = false;
            
            // Сброс биндов
            Globals.KitKey = KeyCode.None;
            Globals.TopKey = KeyCode.None;
            Globals.ReportKey = KeyCode.None;
            Globals.ClanKey = KeyCode.None;
            Globals.CtopKey = KeyCode.None;
            Globals.Custom1Key = KeyCode.None;
            Globals.Custom1Command = "";
            
            // Сброс настроек
            Globals.MenuKey = KeyCode.Insert;
            Globals.LightTheme = false;
        }

        private bool DrawBackButton()
        {
            // Кнопка слева от названия на одной линии (y=15 - на уровне заголовка)
            Render.Rectangle(10f, 15f, 70f, 30f, new Color32(50, 50, 60, 255), 6f);
            Render.String(10f, 15f, 70f, 30f, "← Назад", Color.white, 11, TextAnchor.MiddleCenter, FontStyle.Normal);
            return GUI.Button(new Rect(10f, 15f, 70f, 30f), "", Render.None());
        }

        private void DrawBindButton(string command, ref KeyCode key, string bindId)
        {
            UI.DrawKeybind(command, ref key, bindId);
        }

        private void DrawCustomBindButton(string label, ref KeyCode key, ref string command, string bindId)
        {
            UI.DrawCustomKeybind(label, ref key, ref command, bindId);
        }

        private void Start()
        {
            // Убрано уведомление о загрузке
            base.StartCoroutine(this.GC_Cleaning().WrapToIl2Cpp());
        }

        private void Update()
        {
            // Обработка назначения клавиши меню
            if (Globals.IsWaitingForMenuKey)
            {
                // Сброс через ESC
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    Globals.IsWaitingForMenuKey = false;
                }
                else
                {
                    foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
                    {
                        if (Input.GetKeyDown(key) && key != KeyCode.None && key != KeyCode.Mouse0 && key != KeyCode.Escape)
                        {
                            Globals.MenuKey = key;
                            Globals.IsWaitingForMenuKey = false;
                            break;
                        }
                    }
                }
            }
            
            // Обработка назначения клавиш биндов
            if (Globals.IsWaitingForKey)
            {
                // Сброс бинда через ESC
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    AssignKey(Globals.WaitingForKeyBind, KeyCode.None);
                    Globals.IsWaitingForKey = false;
                    Globals.WaitingForKeyBind = "";
                }
                else
                {
                    foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
                    {
                        if (Input.GetKeyDown(key) && key != KeyCode.None && key != KeyCode.Mouse0 && key != KeyCode.Escape)
                        {
                            // Проверка на дублирование клавиш
                            if (IsKeyAlreadyBound(key, Globals.WaitingForKeyBind))
                            {
                                Notifier.Add("Эта клавиша уже используется другим биндом!", 3f);
                                Globals.IsWaitingForKey = false;
                                Globals.WaitingForKeyBind = "";
                                break;
                            }
                            
                            AssignKey(Globals.WaitingForKeyBind, key);
                            Globals.IsWaitingForKey = false;
                            Globals.WaitingForKeyBind = "";
                            break;
                        }
                    }
                }
            }
            
            // Обработка биндов в игре (только если меню закрыто)
            if (!this.isOpen)
            {
                CheckAndExecuteBind(Globals.KitKey, "kit");
                CheckAndExecuteBind(Globals.TopKey, "top");
                CheckAndExecuteBind(Globals.ReportKey, "report");
                CheckAndExecuteBind(Globals.ClanKey, "clan");
                CheckAndExecuteBind(Globals.CtopKey, "ctop");
                
                if (Globals.Custom1Command != "")
                    CheckAndExecuteBind(Globals.Custom1Key, Globals.Custom1Command);
            }
            
            // Открытие/закрытие меню по настраиваемой клавише
            if (Input.GetKeyUp(Globals.MenuKey))
            {
                this.isOpen = !this.isOpen;
                if (this.isOpen)
                {
                    currentTab = MenuTab.Main;
                }
            }           
        }

        private void CheckAndExecuteBind(KeyCode key, string command)
        {
            if (key != KeyCode.None && Input.GetKeyDown(key))
            {
                ExecuteCommand(command);
            }
        }

        private void ExecuteCommand(string command)
        {
            try
            {
                // Убираем "/" если есть в начале
                if (command.StartsWith("/"))
                    command = command.Substring(1);
                
                // Выполняем команду через консоль как chat.say
                ConsoleSystem.Run(ConsoleSystem.Option.Client, "chat.say", "/" + command);
            }
            catch (System.Exception ex)
            {
                Logger.Output("Ошибка выполнения команды: " + ex.Message, "ExecuteCommand");
            }
        }
        
        private bool IsKeyAlreadyBound(KeyCode key, string currentBindId)
        {
            if (currentBindId != "kit" && Globals.KitKey == key) return true;
            if (currentBindId != "top" && Globals.TopKey == key) return true;
            if (currentBindId != "report" && Globals.ReportKey == key) return true;
            if (currentBindId != "clan" && Globals.ClanKey == key) return true;
            if (currentBindId != "ctop" && Globals.CtopKey == key) return true;
            if (currentBindId != "custom1" && Globals.Custom1Key == key) return true;
            return false;
        }

        private void AssignKey(string bindId, KeyCode key)
        {
            switch (bindId)
            {
                case "kit":
                    Globals.KitKey = key;
                    break;
                case "top":
                    Globals.TopKey = key;
                    break;
                case "report":
                    Globals.ReportKey = key;
                    break;
                case "clan":
                    Globals.ClanKey = key;
                    break;
                case "ctop":
                    Globals.CtopKey = key;
                    break;
                case "custom1":
                    Globals.Custom1Key = key;
                    break;
            }
        }
    }
}