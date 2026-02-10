using System;
using System.Collections.Generic;
using UnityEngine;

namespace EshkaBooster.Utils
{
    public class Notifier
    {
        private static List<Notifier.INotify> Notifies;

        static Notifier()
        {
            Notifier.Notifies = new List<Notifier.INotify>();
        }

        public Notifier()
        {
        }

        public static void Add(string text, float timeout = 3f)
        {
            // Ограничение максимум 1 уведомление
            if (Notifier.Notifies.Count >= 1)
            {
                return;
            }
            
            List<Notifier.INotify> notifies = Notifier.Notifies;
            Notifier.INotify notify = new Notifier.INotify()
            {
                text = text,
                subtitle = String.Empty,
                timeout = timeout,
                createdIn = Time.realtimeSinceStartup,
                position = new Vector2(Screen.width + 350f, 0f) // Начинаем справа за экраном
            };
            notifies.Add(notify);
        }

        public static void Add(string text, string subtitle, float timeout = 3f)
        {
            // Ограничение максимум 1 уведомление
            if (Notifier.Notifies.Count >= 1)
            {
                return;
            }
            
            List<Notifier.INotify> notifies = Notifier.Notifies;
            Notifier.INotify notify = new Notifier.INotify()
            {
                text = text,
                subtitle = subtitle,
                timeout = timeout,
                createdIn = Time.realtimeSinceStartup,
                position = new Vector2(Screen.width + 350f, 0f) // Начинаем справа за экраном
            };
            notifies.Add(notify);
        }

        public static void Render()
        {
            if (Notifier.Notifies.Count != 0)
            {
                float single = 0f;
                for (int i = 0; i < Notifier.Notifies.Count; i++)
                {
                    Notifier.INotify item = Notifier.Notifies[i];
                    bool length = item.subtitle.Length > 0;
                    float single1 = Time.realtimeSinceStartup - item.createdIn;
                    float targetX = Screen.width - 320f; // Позиция справа (320 = ширина уведомления + отступ)
                    
                    if (single1 < item.timeout)
                    {
                        // Плавно выезжаем справа
                        item.position = Vector2.Lerp(item.position, new Vector2(targetX, 0f), Time.deltaTime * item.timeout);
                    }
                    else if (single1 > item.timeout * 2f)
                    {
                        // Плавно уезжаем вправо за экран
                        item.position = Vector2.Lerp(item.position, new Vector2(Screen.width + 350f, 0f), Time.deltaTime * item.timeout);
                        if (item.position.x <= Screen.width + 300f)
                        {
                            goto Label1;
                        }
                        Notifier.Notifies.RemoveAt(i);
                        continue;
                    }
                Label1:
                    float single2 = item.position.x;
                    Utils.Render.Rectangle(single2, 20f + single, 300f, (float)((length ? 80 : 60)), new Color32(24, 24, 24, 255), 8f);
                    Utils.Render.String(item.position.x + 20f, 20f + single, 260f, (float)((length ? 48 : 56)), item.text, Color.white, 16, TextAnchor.MiddleLeft, FontStyle.Normal);
                    if (length)
                    {
                        Utils.Render.String(item.position.x + 20f, 56f + single, 260f, 24f, item.subtitle, Color.gray, 12, TextAnchor.MiddleLeft, FontStyle.Normal);
                    }
                    if (single1 > item.timeout)
                    {
                        float single3 = single1 - item.timeout;
                        if (single3 > item.timeout)
                        {
                            single3 = item.timeout;
                        }
                        Utils.Render.Rectangle(item.position.x + 4f, (float)(20 + ((!length ? 60 : 80) - 10)) + single, 292f, 6f, new Color32(65, 65, 65, 255), 8f);
                        Utils.Render.Rectangle(item.position.x + 4f, (float)(20 + ((length ? 80 : 60) - 10)) + single, 292f / item.timeout * single3, 6f, new Color32(120, 120, 255, 255), 8f);
                    }
                    Notifier.Notifies[i] = item;
                    single = single + (float)((!length ? 80 : 100));                
                }
            }
        }

        private struct INotify
        {
            public string text;

            public string subtitle;

            public float createdIn;

            public float timeout;

            public Vector2 position;
        }
    }
}