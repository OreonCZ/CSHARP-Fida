using System.Security.Cryptography.X509Certificates;

namespace Tetris;

internal class CompositeBrick
{
    public int x;
    public int y;

    public Brick[] bricks;
}