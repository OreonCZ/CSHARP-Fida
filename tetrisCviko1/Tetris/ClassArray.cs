using System.Security.Cryptography.X509Certificates;

namespace Tetris;

class ClassArray
{
    public void Run()
    {
        CompositeBrick[] stages = new CompositeBrick[2];
        stages[0] = CreateT(1, 1);
        stages[1] = CreateT(8, 2);

        for(int i = 0; i < stages.Length; i++)
        {
            CompositeBrick cb = stages[i];
            for (int j = 0; j < cb.bricks.Length; j++)
            {
                Brick b = cb.bricks[j];
                
                Console.SetCursorPosition(cb.x + b.x, cb.y + b.y);
                Console.Write("X");
            }
        }
    }

    private CompositeBrick CreateT(int row, int col)
    {
        CompositeBrick compositeBrick = new CompositeBrick(){ 
            x = col, 
            y = row, 
            bricks = new Brick[]
            {
                new Brick() { x = 0, y = 0 },
                new Brick() { x = 1, y = 0 },
                new Brick() { x = 2, y = 0 },
                new Brick() { x = 1, y = 1 }
            }
        };
        /*
        compositeBrick.x = x;
        compositeBrick.y = y;

        compositeBrick.bricks = new Brick[4];
        compositeBrick.bricks[0] = new Brick();
        compositeBrick.bricks[1] = new Brick();
        compositeBrick.bricks[2] = new Brick();
        compositeBrick.bricks[3] = new Brick();

        */
        return compositeBrick;
    }
}