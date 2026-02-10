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
        private static float CurrentCategoryItemOffsetY = 0f;
        
        // Переменные для перетаскивания
        private static bool isDragging = false;
        private static Vector2 dragOffset = Vector2.zero;
        private static Vector2 lastMousePosition = Vector2.zero;
        
        private static KeyCode[] keyCodes;
        private bool isMenuOpen = false;

        static UI()
        {
        }

        public UI()
        {
        }

        public static void BeginCategory(string name, string description, float h)
        {
            UI.CurrentCategoryItemOffsetY = 10f;
            Render.String(30f, UI.CurrentWindowItemOffsetY, name, Color.white, 16, FontStyle.Bold);
            Vector2 vector2 = Render.StringSize(name, 16, FontStyle.Bold);
            Render.String(30f, UI.CurrentWindowItemOffsetY + vector2.y, 300f, 32f, description, Color.gray, 12, TextAnchor.UpperLeft, FontStyle.Normal);
            Render.Rectangle(20f, UI.CurrentWindowItemOffsetY + vector2.y + 36f, 360f, h, new Color32(30, 30, 40, 255), 8f);
            GUI.BeginGroup(new Rect(20f, UI.CurrentWindowItemOffsetY + vector2.y + 36f, 360f, h));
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
            
            // Отрисовка окна в текущей позиции с заметными закруглениями
            Render.Rectangle(UI.CurrentWindowPosition.x, UI.CurrentWindowPosition.y, w, h, new Color32(20, 20, 26, 255), 10f);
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
            Render.String(0f, 0f, UI.CurrentWindowSize.x, 64f, text, Color.white, 20, TextAnchor.MiddleCenter, FontStyle.Bold);
            UI.CurrentWindowItemOffsetY += 70f;
        }

        public static void Toggle(string name, string description, ref bool state)
        {
            Render.Rectangle(10f, UI.CurrentCategoryItemOffsetY, 340f, 60f, new Color32(22, 22, 28, 255), 6f);
            Render.String(30f, UI.CurrentCategoryItemOffsetY + 12f, name, Color.white, 14, FontStyle.Bold);
            Render.String(30f, UI.CurrentCategoryItemOffsetY + 30f, description, Color.gray, 12, FontStyle.Normal);
            
            // Переключатель в стиле как на скрине (уменьшенный)
            float toggleWidth = 36f; // Уменьшенная ширина
            float toggleHeight = 18f; // Уменьшенная высота
            float toggleX = 330f - toggleWidth; // Позиция остается сдвинутой вправо
            
            // Фон переключателя с закруглениями
            Render.Rectangle(toggleX, UI.CurrentCategoryItemOffsetY + 21f, toggleWidth, toggleHeight, 
                             state ? new Color32(110, 0, 160, 255) : new Color32(47, 47, 52, 100), toggleHeight / 2);
            
            // Индикатор переключателя с закруглениями
            float indicatorSize = toggleHeight - 4;
            float indicatorX = toggleX + 2f + (state ? toggleWidth - indicatorSize - 4f : 0f);
            
            Render.Rectangle(indicatorX, UI.CurrentCategoryItemOffsetY + 23f, indicatorSize, indicatorSize, 
                             state ? new Color32(174, 0, 255, 255) : new Color32(100, 100, 100, 150), indicatorSize / 2);
            
            if (GUI.Button(new Rect(10f, UI.CurrentCategoryItemOffsetY, 340f, 60f), String.Empty, Render.None()))
            {
                state = !state;
            }
            UI.CurrentCategoryItemOffsetY += 65f;
        }
    }
}