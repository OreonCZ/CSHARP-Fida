using System;
using System.Collections.Generic;
using System.Threading;
using System.Runtime.CompilerServices;
using System.Text;

namespace Tetris;

public class JaggedArray
{

    void CreateT(int x, int y, bool[][] tempArray)
    {
        tempArray[y][x] = true;
        tempArray[y][x + 1] = true;
        tempArray[y][x + 2] = true;
        tempArray[y + 1][x + 1] = true;

    }

    void MoveBricks(bool[][] tempArray)
    {
        for(int i = tempArray.Length - 1; i > 0; i--)
        {
            tempArray[i] = tempArray[i - 1];
        }
        tempArray[0] = new bool[tempArray[0].Length];
    }


    public void Run()
    {
        bool[][] arrayCube = new bool[20][];
        for(int i = 0; i < arrayCube.Length; i++){
            arrayCube[i] = new bool[10];
        }

        CreateT(1, 1, arrayCube);
        CreateT(5, 4, arrayCube);

        while (true)
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();


            Render(arrayCube);
            Thread.Sleep(1000);

            MoveBricks(arrayCube);
        }
    }

    private void Render(bool[][] arrayCube)
    {
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.BackgroundColor = ConsoleColor.White;

        for (int r = 0; r < arrayCube.Length; r++)
        {
            for(int c = 0; c < arrayCube[r].Length; c++)
            {
                if(arrayCube[r][c]) Console.Write("\u2588\u2588");
                else Console.Write("  ");
            }

            Console.WriteLine();
        }
    }   
}

