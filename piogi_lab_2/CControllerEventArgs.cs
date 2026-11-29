using System;
using System.Windows.Shapes;

namespace piogi_lab_2
{
    // Сигнатура обработчиков событий сцены (сферы)
    public delegate void SceneEvent(object sender, CControllerEventArgs e);

    // Аргументы события: спрайт сферы и опциональное сообщение
    public class CControllerEventArgs : EventArgs
    {
        public Ellipse sprite;
        public string msg = "";

        public CControllerEventArgs(Ellipse sprite)
        {
            this.sprite = sprite;
        }
    }
}
