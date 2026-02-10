using BepInEx.Configuration;
using Il2CppSystem;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Object = Il2CppSystem.Object;
using String = Il2CppSystem.String;


namespace EshkaBooster.Utils
{
    public class UI
    {
        // Позиция и размер окна
        private static Vector2 CurrentWindowPosition = Vector2.zero;
        private static Vector2 CurrentWindowSize = Vector2.zero;
        private static float CurrentWindowItemOffsetY = 0f;
        public static float CurrentCategoryItemOffsetY = 0f; // Изменили на public
        
        // Переменные для перетаскивания
        private static bool isDragging = false;
        private static Vector2 dragOffset = Vector2.zero;
        private static Vector2 lastMousePosition = Vector2.zero;
        
        // Словарь для хранения состояния анимации чекбоксов
        private static Dictionary<string, float> checkboxAnimations = new Dictionary<string, float>();
        
        private static KeyCode[] keyCodes;
        private bool isMenuOpen = false;

        // Цвета темы
        public static class Theme
        {
            // Темная тема
            public static Color32 DarkWindowBg = new Color32(24, 24, 30, 255);
            public static Color32 DarkCategoryBg = new Color32(45, 45, 55, 255);
            public static Color32 DarkItemBg = new Color32(55, 55, 65, 255);
            public static Color32 DarkItemBgSub = new Color32(50, 50, 60, 255);
            public static Color32 DarkItemBgSubDisabled = new Color32(35, 35, 43, 200);
            public static Color DarkTextShadow = new Color(0.3f, 0.3f, 0.4f, 0.5f);
            public static Color DarkTextSecondary = new Color(0.9f, 0.9f, 0.9f);
            
            // Светлая тема
            public static Color32 LightWindowBg = new Color32(240, 240, 245, 255);
            public static Color32 LightCategoryBg = new Color32(220, 220, 230, 255);
            public static Color32 LightItemBg = new Color32(255, 255, 255, 255);
            public static Color32 LightItemBgSub = new Color32(245, 245, 250, 255);
            public static Color32 LightItemBgSubDisabled = new Color32(230, 230, 235, 200);
            public static Color LightTextShadow = new Color(0.7f, 0.7f, 0.75f, 0.3f);
            public static Color LightTextSecondary = new Color(0.2f, 0.2f, 0.2f);
            
            // Получение текущих цветов в зависимости от темы
            public static Color32 WindowBg => Globals.LightTheme ? LightWindowBg : DarkWindowBg;
            public static Color32 CategoryBg => Globals.LightTheme ? LightCategoryBg : DarkCategoryBg;
            public static Color32 ItemBg => Globals.LightTheme ? LightItemBg : DarkItemBg;
            public static Color32 ItemBgSub => Globals.LightTheme ? LightItemBgSub : DarkItemBgSub;
            public static Color32 ItemBgSubDisabled => Globals.LightTheme ? LightItemBgSubDisabled : DarkItemBgSubDisabled;
            public static Color TextShadow => Globals.LightTheme ? LightTextShadow : DarkTextShadow;
            public static Color TextSecondary => Globals.LightTheme ? LightTextSecondary : DarkTextSecondary;
            public static Color TextPrimary => Globals.LightTheme ? Color.black : Color.white;
        }

        static UI()
        {
        }

        public UI()
        {
        }

        public static void BeginCategory(string name, string description, float h)
        {
            UI.CurrentCategoryItemOffsetY = 10f;
            Render.String(30f, UI.CurrentWindowItemOffsetY, name, Theme.TextPrimary, 16, FontStyle.Bold);
            Vector2 vector2 = Render.StringSize(name, 16, FontStyle.Bold);
            Render.String(30f, UI.CurrentWindowItemOffsetY + vector2.y, 300f, 32f, description, Theme.TextSecondary, 12, TextAnchor.UpperLeft, FontStyle.Normal);
            // Используем цвет темы
            float categoryWidth = UI.CurrentWindowSize.x - 40f;
            Render.Rectangle(20f, UI.CurrentWindowItemOffsetY + vector2.y + 36f, categoryWidth, h, Theme.CategoryBg, 8f);
            GUI.BeginGroup(new Rect(20f, UI.CurrentWindowItemOffsetY + vector2.y + 36f, categoryWidth, h));
            UI.CurrentWindowItemOffsetY = UI.CurrentWindowItemOffsetY + (UI.CurrentWindowItemOffsetY + vector2.y + 36f + h);
        }

        public static void BeginWindow(float x, float y, float w, float h)
        {
            // Устанавливаем начальную позицию, если она не установлена
            if (UI.CurrentWindowPosition == Vector2.zero)
            {
                UI.CurrentWindowPosition = new Vector2(x, y);
            }
            
            UI.CurrentWindowItemOffsetY = 0f;
            UI.CurrentWindowSize = new Vector2(w, h);
            
            // Логика для перетаскивания окна
            HandleDragging();
            
            // Отрисовка окна в текущей позиции с цветом темы
            Render.Rectangle(UI.CurrentWindowPosition.x, UI.CurrentWindowPosition.y, w, h, Theme.WindowBg, 10f);
            GUI.BeginGroup(new Rect(UI.CurrentWindowPosition.x, UI.CurrentWindowPosition.y, w, h), String.Empty, Render.None());
        }
        
        private static void HandleDragging()
        {
            // Получаем текущие координаты мыши в системе координат GUI
            Vector2 mousePosition = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
            
            // Проверяем, не изменилась ли позиция мыши (для предотвращения глитчей при обновлении GUI)
            if (lastMousePosition != Vector2.zero && Vector2.Distance(lastMousePosition, mousePosition) > 100f)
            {
                isDragging = false;
            }
            
            lastMousePosition = mousePosition;
            
            // Область для перетаскивания (заголовок окна)
            Rect dragArea = new Rect(UI.CurrentWindowPosition.x, UI.CurrentWindowPosition.y, UI.CurrentWindowSize.x, 64f);
            
            // Проверяем попадание мыши в область заголовка
            bool isMouseInDragArea = mousePosition.x >= dragArea.x && 
                                    mousePosition.x <= dragArea.x + dragArea.width && 
                                    mousePosition.y >= dragArea.y && 
                                    mousePosition.y <= dragArea.y + dragArea.height;
            
            // Если нажата левая кнопка мыши и курсор находится над областью заголовка
            if (Input.GetMouseButtonDown(0) && isMouseInDragArea)
            {
                isDragging = true;
                dragOffset = new Vector2(mousePosition.x - UI.CurrentWindowPosition.x, mousePosition.y - UI.CurrentWindowPosition.y);
            }
            
            // Если отпущена левая кнопка мыши, прекращаем перетаскивание
            if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;
            }
            
            // Если окно перетаскивается, обновляем его позицию
            if (isDragging)
            {
                UI.CurrentWindowPosition = new Vector2(mousePosition.x - dragOffset.x, mousePosition.y - dragOffset.y);
                
                // Ограничиваем позицию, чтобы окно не выходило за пределы экрана
                UI.CurrentWindowPosition.x = Mathf.Clamp(UI.CurrentWindowPosition.x, 0, Screen.width - UI.CurrentWindowSize.x);
                UI.CurrentWindowPosition.y = Mathf.Clamp(UI.CurrentWindowPosition.y, 0, Screen.height - UI.CurrentWindowSize.y);
            }
        }

        public static void EndCategory()
        {
            GUI.EndGroup();
        }

        public static void EndWindow()
        {
            GUI.EndGroup();
        }

        // Возвращает true, если курсор находится над областью с указанными координатами
        private static bool isHover(float x, float y, float w, float h)
        {
            Vector2 mousePosition = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
            return mousePosition.x >= x && mousePosition.x <= x + w && mousePosition.y >= y && mousePosition.y <= y + h;
        }

        public static void Title(string text, Color32 color)
        {
            Render.String(0f, 0f, UI.CurrentWindowSize.x, 64f, text, Theme.TextPrimary, 20, TextAnchor.MiddleCenter, FontStyle.Bold);
            UI.CurrentWindowItemOffsetY += 70f;
        }

        public static void Toggle(string name, string description, ref bool state)
        {
            // Используем цвет темы
            Render.Rectangle(10f, UI.CurrentCategoryItemOffsetY, 340f, 60f, Theme.ItemBg, 6f);
            
            // Свечение для заголовка (тень)
            Render.String(31f, UI.CurrentCategoryItemOffsetY + 13f, name, Theme.TextShadow, 14, FontStyle.Bold);
            Render.String(30f, UI.CurrentCategoryItemOffsetY + 12f, name, Theme.TextPrimary, 14, FontStyle.Bold);
            
            // Свечение для описания
            Render.String(31f, UI.CurrentCategoryItemOffsetY + 31f, description, Theme.TextShadow, 12, FontStyle.Normal);
            Render.String(30f, UI.CurrentCategoryItemOffsetY + 30f, description, Theme.TextSecondary, 12, FontStyle.Normal);
            
            // Квадратный чекбокс с анимацией
            float checkboxSize = 20f;
            float checkboxX = 330f - checkboxSize;
            float checkboxY = UI.CurrentCategoryItemOffsetY + 20f;
            
            // Получаем или создаем значение анимации для этого чекбокса
            string checkboxKey = name + "_" + UI.CurrentCategoryItemOffsetY;
            if (!checkboxAnimations.ContainsKey(checkboxKey))
            {
                checkboxAnimations[checkboxKey] = state ? 1f : 0f;
            }
            
            // Плавная анимация
            float targetValue = state ? 1f : 0f;
            float currentValue = checkboxAnimations[checkboxKey];
            float animSpeed = 8f * Time.deltaTime;
            
            if (currentValue < targetValue)
            {
                currentValue = Mathf.Min(currentValue + animSpeed, targetValue);
            }
            else if (currentValue > targetValue)
            {
                currentValue = Mathf.Max(currentValue - animSpeed, targetValue);
            }
            
            checkboxAnimations[checkboxKey] = currentValue;
            
            // Яркий фон чекбокса
            Render.Rectangle(checkboxX, checkboxY, checkboxSize, checkboxSize, 
                             new Color32(70, 70, 80, 255), 4f);
            
            // Плавная заливка цветом с анимацией
            if (currentValue > 0f)
            {
                float fillSize = (checkboxSize - 6f) * currentValue;
                float fillOffset = (checkboxSize - 6f - fillSize) / 2f;
                
                // Яркий фиолетовый цвет
                byte alpha = (byte)(255 * currentValue);
                Render.Rectangle(checkboxX + 3f + fillOffset, checkboxY + 3f + fillOffset, fillSize, fillSize, 
                                 new Color32(150, 50, 220, alpha), 2f);
            }
            
            if (GUI.Button(new Rect(10f, UI.CurrentCategoryItemOffsetY, 340f, 60f), String.Empty, Render.None()))
            {
                state = !state;
            }
            UI.CurrentCategoryItemOffsetY += 65f;
        }

        public static void SmallToggle(string name, ref bool state, bool enabled)
        {
            // Маленький чекбокс с отступом слева
            float offsetX = 40f; // Отступ слева для подпунктов
            
            // Используем цвет как в главном меню, но чуть темнее для подпунктов
            Color bgColor = enabled ? new Color32(50, 50, 60, 255) : new Color32(35, 35, 43, 200);
            Render.Rectangle(offsetX, UI.CurrentCategoryItemOffsetY, 300f, 35f, bgColor, 4f);
            
            // Текст со свечением
            if (enabled)
            {
                Render.String(offsetX + 16f, UI.CurrentCategoryItemOffsetY + 11f, name, new Color(0.3f, 0.3f, 0.4f, 0.5f), 11, FontStyle.Normal);
                Render.String(offsetX + 15f, UI.CurrentCategoryItemOffsetY + 10f, name, Color.white, 11, FontStyle.Normal);
            }
            else
            {
                Render.String(offsetX + 15f, UI.CurrentCategoryItemOffsetY + 10f, name, new Color(0.5f, 0.5f, 0.5f), 11, FontStyle.Normal);
            }
            
            // Маленький квадратный чекбокс
            float checkboxSize = 14f;
            float checkboxX = offsetX + 280f - checkboxSize;
            float checkboxY = UI.CurrentCategoryItemOffsetY + 10.5f;
            
            // Получаем или создаем значение анимации для этого чекбокса
            string checkboxKey = name + "_small_" + UI.CurrentCategoryItemOffsetY;
            if (!checkboxAnimations.ContainsKey(checkboxKey))
            {
                checkboxAnimations[checkboxKey] = state ? 1f : 0f;
            }
            
            // Плавная анимация
            float targetValue = state ? 1f : 0f;
            float currentValue = checkboxAnimations[checkboxKey];
            float animSpeed = 8f * Time.deltaTime;
            
            if (currentValue < targetValue)
            {
                currentValue = Mathf.Min(currentValue + animSpeed, targetValue);
            }
            else if (currentValue > targetValue)
            {
                currentValue = Mathf.Max(currentValue - animSpeed, targetValue);
            }
            
            checkboxAnimations[checkboxKey] = currentValue;
            
            // Фон чекбокса (ярче если активен)
            Color checkboxBg = enabled ? new Color32(70, 70, 80, 255) : new Color32(40, 40, 45, 255);
            Render.Rectangle(checkboxX, checkboxY, checkboxSize, checkboxSize, checkboxBg, 3f);
            
            // Плавная заливка цветом с анимацией
            if (currentValue > 0f && enabled)
            {
                float fillSize = (checkboxSize - 4f) * currentValue;
                float fillOffset = (checkboxSize - 4f - fillSize) / 2f;
                
                // Яркий фиолетовый цвет
                byte alpha = (byte)(255 * currentValue);
                Render.Rectangle(checkboxX + 2f + fillOffset, checkboxY + 2f + fillOffset, fillSize, fillSize, 
                                 new Color32(150, 50, 220, alpha), 1.5f);
            }
            
            // Кнопка активна только если главный чекбокс включен
            if (enabled && GUI.Button(new Rect(offsetX, UI.CurrentCategoryItemOffsetY, 300f, 35f), String.Empty, Render.None()))
            {
                state = !state;
            }
            
            UI.CurrentCategoryItemOffsetY += 40f;
        }

        public static bool SmallToggleWithReturn(string name, ref bool state, bool enabled)
        {
            // Маленький чекбокс с отступом слева
            float offsetX = 40f; // Отступ слева для подпунктов
            
            // Используем цвет темы
            Color bgColor = enabled ? Theme.ItemBgSub : Theme.ItemBgSubDisabled;
            Render.Rectangle(offsetX, UI.CurrentCategoryItemOffsetY, 300f, 35f, bgColor, 4f);
            
            // Текст со свечением
            if (enabled)
            {
                Render.String(offsetX + 16f, UI.CurrentCategoryItemOffsetY + 11f, name, Theme.TextShadow, 11, FontStyle.Normal);
                Render.String(offsetX + 15f, UI.CurrentCategoryItemOffsetY + 10f, name, Theme.TextPrimary, 11, FontStyle.Normal);
            }
            else
            {
                Render.String(offsetX + 15f, UI.CurrentCategoryItemOffsetY + 10f, name, new Color(0.5f, 0.5f, 0.5f), 11, FontStyle.Normal);
            }
            
            // Маленький квадратный чекбокс
            float checkboxSize = 14f;
            float checkboxX = offsetX + 280f - checkboxSize;
            float checkboxY = UI.CurrentCategoryItemOffsetY + 10.5f;
            
            // Получаем или создаем значение анимации для этого чекбокса
            string checkboxKey = name + "_small_" + UI.CurrentCategoryItemOffsetY;
            if (!checkboxAnimations.ContainsKey(checkboxKey))
            {
                checkboxAnimations[checkboxKey] = state ? 1f : 0f;
            }
            
            // Плавная анимация
            float targetValue = state ? 1f : 0f;
            float currentValue = checkboxAnimations[checkboxKey];
            float animSpeed = 8f * Time.deltaTime;
            
            if (currentValue < targetValue)
            {
                currentValue = Mathf.Min(currentValue + animSpeed, targetValue);
            }
            else if (currentValue > targetValue)
            {
                currentValue = Mathf.Max(currentValue - animSpeed, targetValue);
            }
            
            checkboxAnimations[checkboxKey] = currentValue;
            
            // Фон чекбокса (ярче если активен)
            Color checkboxBg = enabled ? new Color32(70, 70, 80, 255) : new Color32(40, 40, 45, 255);
            Render.Rectangle(checkboxX, checkboxY, checkboxSize, checkboxSize, checkboxBg, 3f);
            
            // Плавная заливка цветом с анимацией
            if (currentValue > 0f && enabled)
            {
                float fillSize = (checkboxSize - 4f) * currentValue;
                float fillOffset = (checkboxSize - 4f - fillSize) / 2f;
                
                // Яркий фиолетовый цвет
                byte alpha = (byte)(255 * currentValue);
                Render.Rectangle(checkboxX + 2f + fillOffset, checkboxY + 2f + fillOffset, fillSize, fillSize, 
                                 new Color32(150, 50, 220, alpha), 1.5f);
            }
            
            bool changed = false;
            
            // Кнопка активна только если главный чекбокс включен
            if (enabled && GUI.Button(new Rect(offsetX, UI.CurrentCategoryItemOffsetY, 300f, 35f), String.Empty, Render.None()))
            {
                state = !state;
                changed = true;
            }
            
            UI.CurrentCategoryItemOffsetY += 40f;
            
            return changed;
        }

        public static void DrawKeybind(string command, ref KeyCode key, string bindId)
        {
            // Используем цвет темы
            Render.Rectangle(10f, UI.CurrentCategoryItemOffsetY, 390f, 32f, Theme.ItemBg, 4f);
            
            // Команда слева со свечением
            Render.String(21f, UI.CurrentCategoryItemOffsetY + 10f, command, Theme.TextShadow, 12, FontStyle.Bold);
            Render.String(20f, UI.CurrentCategoryItemOffsetY + 9f, command, Theme.TextPrimary, 12, FontStyle.Bold);
            
            // Кнопка для назначения клавиши справа (компактнее)
            float buttonX = 310f;
            float buttonY = UI.CurrentCategoryItemOffsetY + 6f;
            string keyText = key == KeyCode.None ? "Клавиша" : key.ToString();
            
            bool isWaiting = Globals.IsWaitingForKey && Globals.WaitingForKeyBind == bindId;
            Color32 buttonColor = isWaiting ? new Color32(100, 50, 150, 255) : new Color32(70, 70, 80, 255);
            
            Render.Rectangle(buttonX, buttonY, 70f, 20f, buttonColor, 3f);
            Render.String(buttonX, buttonY, 70f, 20f, keyText, Color.white, 10, TextAnchor.MiddleCenter, FontStyle.Normal);
            
            if (GUI.Button(new Rect(buttonX, buttonY, 70f, 20f), "", Render.None()))
            {
                Globals.IsWaitingForKey = true;
                Globals.WaitingForKeyBind = bindId;
            }
            
            UI.CurrentCategoryItemOffsetY += 36f;
        }

        public static void DrawCustomKeybind(string label, ref KeyCode key, ref string command, string bindId)
        {
            // Используем цвет как в главном меню
            Render.Rectangle(10f, UI.CurrentCategoryItemOffsetY, 390f, 50f, new Color32(55, 55, 65, 255), 4f);
            
            // Лейбл слева со свечением
            Render.String(21f, UI.CurrentCategoryItemOffsetY + 7f, label, new Color(0.3f, 0.3f, 0.4f, 0.5f), 12, FontStyle.Bold);
            Render.String(20f, UI.CurrentCategoryItemOffsetY + 6f, label, Color.white, 12, FontStyle.Bold);
            
            // Поле ввода команды (увеличили ширину)
            float inputX = 20f;
            float inputY = UI.CurrentCategoryItemOffsetY + 24f;
            
            bool isEditing = Globals.IsEditingCommand && Globals.EditingCommandId == bindId;
            Color32 inputBgColor = isEditing ? new Color32(40, 40, 50, 255) : new Color32(35, 35, 43, 255);
            Render.Rectangle(inputX, inputY, 280f, 20f, inputBgColor, 3f);
            
            string displayText = command == "" ? "Введите команду..." : command;
            Color textColor = command == "" ? new Color(0.5f, 0.5f, 0.5f) : Color.white;
            Render.String(inputX + 5f, inputY + 4f, displayText, textColor, 10, FontStyle.Normal);
            
            // Клик для начала редактирования
            if (GUI.Button(new Rect(inputX, inputY, 280f, 20f), "", Render.None()))
            {
                Globals.IsEditingCommand = true;
                Globals.EditingCommandId = bindId;
            }
            
            // Обработка ввода текста (только если не ждем назначения клавиши)
            if (isEditing && !Globals.IsWaitingForKey)
            {
                Event e = Event.current;
                if (e.type == EventType.KeyDown)
                {
                    if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
                    {
                        // Завершить редактирование
                        Globals.IsEditingCommand = false;
                        Globals.EditingCommandId = "";
                    }
                    else if (e.keyCode == KeyCode.Backspace)
                    {
                        if (command.Length > 0)
                        {
                            command = command.Substring(0, command.Length - 1);
                        }
                    }
                    else if (e.keyCode == KeyCode.Escape)
                    {
                        // Отменить редактирование
                        Globals.IsEditingCommand = false;
                        Globals.EditingCommandId = "";
                    }
                    else if (e.character != '\0' && !char.IsControl(e.character))
                    {
                        // Проверка лимита в 8 символов
                        if (command.Length >= 8)
                        {
                            // Показываем уведомление только если еще не показывали
                            if (!Globals.CommandLimitWarningShown)
                            {
                                Notifier.Add("Максимум 8 символов!", 2f);
                                Globals.CommandLimitWarningShown = true;
                            }
                        }
                        else
                        {
                            // Добавить символ
                            command += e.character;
                            Globals.CommandLimitWarningShown = false;
                        }
                    }
                }
            }
            
            // Кнопка для назначения клавиши справа
            float buttonX = 310f;
            float buttonY = UI.CurrentCategoryItemOffsetY + 15f;
            string keyText = key == KeyCode.None ? "Клавиша" : key.ToString();
            
            bool isWaiting = Globals.IsWaitingForKey && Globals.WaitingForKeyBind == bindId;
            Color32 buttonColor = isWaiting ? new Color32(100, 50, 150, 255) : new Color32(70, 70, 80, 255);
            
            Render.Rectangle(buttonX, buttonY, 70f, 20f, buttonColor, 3f);
            Render.String(buttonX, buttonY, 70f, 20f, keyText, Color.white, 10, TextAnchor.MiddleCenter, FontStyle.Normal);
            
            if (GUI.Button(new Rect(buttonX, buttonY, 70f, 20f), "", Render.None()))
            {
                // Завершаем редактирование команды перед назначением клавиши
                Globals.IsEditingCommand = false;
                Globals.EditingCommandId = "";
                
                Globals.IsWaitingForKey = true;
                Globals.WaitingForKeyBind = bindId;
            }
            
            UI.CurrentCategoryItemOffsetY += 54f;
        }
    }
}