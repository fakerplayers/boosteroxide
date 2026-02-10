using System;
using UnityEngine;

namespace EshkaBooster.Utils
{
    public class Render
    {
        private static Color textureColor;

        private static Texture2D texture;

        private static GUIStyle none;

        public Render()
        {
        }

        public static GUIStyle None()
        {
            if (Render.none == null)
            {
                Render.none = new GUIStyle();
            }
            return Render.none;
        }

        public static void Rectangle(float x, float y, float w, float h, Color color, float rounding = 0f)
        {
            GUI.DrawTexture(new Rect(x, y, w, h), Render.Texture(color), ScaleMode.StretchToFill, false, 1f, color, 0f, rounding);
        }

        public static void RectangleOutlined(float x, float y, float w, float h, float thickness, Color color, float rounding = 0f)
        {
            GUI.DrawTexture(new Rect(x, y, w, h), Render.Texture(color), ScaleMode.StretchToFill, false, 1f, color, thickness, rounding);
        }
        public static void RectangleWithShadow(float x, float y, float w, float h, Color backgroundColor, Color shadowColor, float shadowOffset)
        {
            
            GUI.color = shadowColor;
            GUI.DrawTexture(new Rect(x + shadowOffset, y + shadowOffset, w, h), Texture(shadowColor));

            
            GUI.color = Color.white; 
            GUI.DrawTexture(new Rect(x, y, w, h), Texture(backgroundColor));
        }
        public static void String(float x, float y, string text, Color color, int fontSize = 16, FontStyle fontStyle = 0)
        {
            GUI.skin.label.fontSize = fontSize;
            GUI.skin.label.alignment = TextAnchor.UpperLeft;
            GUI.skin.label.fontStyle = fontStyle;
            GUI.skin.label.normal.textColor = color;
            Vector2 vector2 = GUI.skin.label.CalcSize(new GUIContent(text));
            GUI.Label(new Rect(x, y, vector2.x + 4f, vector2.y + 4f), text);
        }

        public static void String(float x, float y, float w, float h, string text, Color color, int fontSize = 16, TextAnchor alignment = 0, FontStyle fontStyle = 0)
        {
            GUI.skin.label.fontSize = fontSize;
            GUI.skin.label.alignment = alignment;
            GUI.skin.label.fontStyle = fontStyle;
            GUI.skin.label.normal.textColor = color;
            GUI.Label(new Rect(x, y, w, h), text);
        }

        public static Vector2 StringSize(string text, int fontSize = 16, FontStyle fontStyle = 0)
        {
            GUI.skin.label.fontSize = fontSize;
            GUI.skin.label.alignment = TextAnchor.UpperLeft;
            GUI.skin.label.fontStyle = fontStyle;
            return GUI.skin.label.CalcSize(new GUIContent(text));
        }

        private static Texture2D Texture(Color color)
        {
            if (Render.texture == null)
            {
                Render.texture = new Texture2D(1, 1);
                Render.textureColor = new Color(1f, 0f, 0f, 0f);
            }
            if (Render.textureColor != color)
            {
                Render.texture.SetPixel(0, 0, color);
                Render.texture.Apply();
                Render.textureColor = color;
            }
            return Render.texture;
        }
    }
}