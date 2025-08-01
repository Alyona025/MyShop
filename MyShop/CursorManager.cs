using System;

namespace MyShop
{
    class CursorManager
    {
        private static int startPositionX;
        private static int startPositionY;

        public static void MoveCursor(int currentLeft, int currentTop )
        {
            // Сохраняем текущие координаты курсора
            startPositionX = Console.CursorLeft;
            startPositionY = Console.CursorTop;

            // Перемещаем курсор в новое место
            Console.SetCursorPosition(currentLeft, currentTop);

        }

        public static void ReturnsCourses()
        {
            // Перемещаем курсор в предыдущую позицию 
            Console.SetCursorPosition(0, 0);
        }


    }
}
