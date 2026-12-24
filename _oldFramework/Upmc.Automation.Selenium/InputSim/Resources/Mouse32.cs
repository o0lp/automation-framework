using System.Diagnostics;
using System.Numerics;
using Upmc.Automation.Selenium.InputSim.Resources.Natives;

namespace Upmc.Automation.Selenium.InputSim.Resources;

internal class Mouse32 : IMouse32
{
    public void InterpolateCursorPositionRelative(Vector2 coordinates, float t)
    {
        float x = 0;
        float y = 0;
        var deltaTime = 0.0f;
        var input = new INPUT[1];
        var passedTime = 0.0f;

        input[0].Type = InputType.Mouse;
        input[0].Group.Mouse.Flags = MouseFlags.Move;

        var watch = new Stopwatch();

        while (passedTime <= t)
        {
            watch.Restart();
            x += ((int)coordinates.X / t) * deltaTime - (int)(((int)coordinates.X / t) * deltaTime) - (int)x;
            y += ((int)coordinates.Y / t) * deltaTime - (int)(((int)coordinates.Y / t) * deltaTime) - (int)y;

            input[0].Group.Mouse.x = (int)((int)coordinates.X / t * deltaTime + (int)x);
            input[0].Group.Mouse.y = (int)((int)coordinates.Y / t * deltaTime + (int)y);
            InputDispatcher.DispatchInput(input);
            passedTime += deltaTime;
            deltaTime = (float)watch.Elapsed.TotalMilliseconds / 1000f;
        }
    }

    public void InterpolateCursorPositionAbsolute(Vector2 startCoordinates, Vector2 endCoordinates, float t, bool useNormalizedCoordinates = true, bool virtualDesktop = false)
    {
        if (virtualDesktop && useNormalizedCoordinates)
        {
            throw new ArgumentException("'NormalizedCoordinates can't be used together with 'VirtualDesktop'.");
        }

        var input = new INPUT[1];

        input[0].Type = InputType.Mouse;

        if (virtualDesktop)
        {
            input[0].Group.Mouse.Flags = MouseFlags.Move | MouseFlags.Absolute | MouseFlags.VirtualDesk;
        } else
        {
            input[0].Group.Mouse.Flags = MouseFlags.Move | MouseFlags.Absolute;
        }

        input[0].Group.Mouse.x = (int)startCoordinates.X;
        input[0].Group.Mouse.y = (int)startCoordinates.Y;
        InputDispatcher.DispatchInput(input);

        var passedTime = 0.0f;
        var deltaTime = 0.0f;
        var watch = new Stopwatch();

        while (passedTime <= t)
        {
            watch.Restart();

            var j = (endCoordinates.X / t) * passedTime + startCoordinates.X;
            var k = (endCoordinates.Y / t) * passedTime + startCoordinates.Y;

            if (useNormalizedCoordinates)
            {
                input[0].Group.Mouse.x = (int)((65535.0 / NativeMethods.GetSystemMetrics(0)) * (int)j);
                input[0].Group.Mouse.y = (int)((65535.0 / NativeMethods.GetSystemMetrics(1)) * (int)k);
            } else
            {
                input[0].Group.Mouse.x = (int)j;
                input[0].Group.Mouse.y = (int)k;
            }

            InputDispatcher.DispatchInput(input);
            passedTime += deltaTime;
            deltaTime = (float)watch.Elapsed.TotalMilliseconds / 1000f;
        }
    }

    public void SetCursorPositionAbsolute(Vector2 coordinates, bool useNormalizedCoordinates = true, bool virtualDesktop = false)
    {
        if (virtualDesktop && useNormalizedCoordinates)
        {
            throw new ArgumentException("'NormalizedCoordinates can't be used together with 'VirtualDesktop'.");
        }

        var input = new INPUT[1];
        input[0].Type = InputType.Mouse;

        if (virtualDesktop)
        {
            input[0].Group.Mouse.Flags = MouseFlags.Move | MouseFlags.Absolute | MouseFlags.VirtualDesk;
        } else
        {
            input[0].Group.Mouse.Flags = MouseFlags.Move | MouseFlags.Absolute;
        }

        if (useNormalizedCoordinates)
        {
            input[0].Group.Mouse.x = (int)((65535.0 / NativeMethods.GetSystemMetrics(0)) * (int)coordinates.X);
            input[0].Group.Mouse.y = (int)((65535.0 / NativeMethods.GetSystemMetrics(1)) * (int)coordinates.Y);
        } else
        {
            input[0].Group.Mouse.x = (int)coordinates.X;
            input[0].Group.Mouse.y = (int)coordinates.X;
        }
        InputDispatcher.DispatchInput(input);
    }

    public void SetCursorPositionRelative(Vector2 coordinates)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Mouse;
        input[0].Group.Mouse.x = (int)coordinates.X;
        input[0].Group.Mouse.y = (int)coordinates.Y;
        input[0].Group.Mouse.Flags = MouseFlags.Move;

        InputDispatcher.DispatchInput(input);
    }

    public void KeyDown(MouseButton32 button)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Mouse;

        switch (button)
        {
            case MouseButton32.left:
                input[0].Group.Mouse.Flags = MouseFlags.LeftDown;
                break;

            case MouseButton32.right:
                input[0].Group.Mouse.Flags = MouseFlags.RightDown;
                break;

            case MouseButton32.middle:
                input[0].Group.Mouse.Flags = MouseFlags.MiddleDown;
                break;

            case MouseButton32.fourth:
                input[0].Group.Mouse.MouseData = (uint)MouseData.XButton1;
                input[0].Group.Mouse.Flags = MouseFlags.XDown;
                break;

            case MouseButton32.fifth:
                input[0].Group.Mouse.MouseData = (uint)MouseData.XButton2;
                input[0].Group.Mouse.Flags = MouseFlags.XDown;
                break;
        }

        InputDispatcher.DispatchInput(input);
    }

    public void KeyUp(MouseButton32 button)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Mouse;

        switch (button)
        {
            case MouseButton32.left:
                input[0].Group.Mouse.Flags = MouseFlags.LeftUp;
                break;

            case MouseButton32.right:
                input[0].Group.Mouse.Flags = MouseFlags.RightUp;
                break;

            case MouseButton32.middle:
                input[0].Group.Mouse.Flags = MouseFlags.MiddleUp;
                break;

            case MouseButton32.fourth:
                input[0].Group.Mouse.MouseData = (uint)MouseData.XButton1;
                input[0].Group.Mouse.Flags = MouseFlags.XUp;
                break;

            case MouseButton32.fifth:
                input[0].Group.Mouse.MouseData = (uint)MouseData.XButton2;
                input[0].Group.Mouse.Flags = MouseFlags.XUp;
                break;
        }

        InputDispatcher.DispatchInput(input);
    }

    public void KeyPress(MouseButton32 button)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Mouse;
        var up = MouseFlags.Null;

        switch (button)
        {
            case MouseButton32.left:
                input[0].Group.Mouse.Flags = MouseFlags.LeftDown;
                up = MouseFlags.LeftUp;
                break;

            case MouseButton32.right:
                input[0].Group.Mouse.Flags = MouseFlags.RightDown;
                up = MouseFlags.RightUp;
                break;

            case MouseButton32.middle:
                input[0].Group.Mouse.Flags = MouseFlags.MiddleDown;
                up = MouseFlags.MiddleUp;
                break;

            case MouseButton32.fourth:
                input[0].Group.Mouse.MouseData = (uint)MouseData.XButton1;
                input[0].Group.Mouse.Flags = MouseFlags.XDown;
                up = MouseFlags.XUp;
                break;

            case MouseButton32.fifth:
                input[0].Group.Mouse.MouseData = (uint)MouseData.XButton2;
                input[0].Group.Mouse.Flags = MouseFlags.XDown;
                up = MouseFlags.XUp;
                break;
        }

        InputDispatcher.DispatchInput(input);
        input[0].Group.Mouse.Flags = up;
        InputDispatcher.DispatchInput(input);
    }

    public void VerticalWheel(int scroll)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Mouse;
        input[0].Group.Mouse.MouseData = (uint)((int)MouseData.DefaultScroll * scroll);
        input[0].Group.Mouse.Flags = MouseFlags.VerticalWheel;
        InputDispatcher.DispatchInput(input);
    }

    public void HorizontalWheel(int scroll)
    {
        var input = new INPUT[1];

        input[0].Type = InputType.Mouse;
        input[0].Group.Mouse.MouseData = (uint)((int)MouseData.DefaultScroll * scroll);
        input[0].Group.Mouse.Flags = MouseFlags.HorizontalWheel;
        InputDispatcher.DispatchInput(input);
    }

    public void Sleep(int milliseconds) => milliseconds.MatchApplicationTimeout().WaitForCustomTaskAsync().AsTaskResultAsync();

    public void Sleep(TimeSpan timeSpan) => timeSpan.Milliseconds.MatchApplicationTimeout().WaitForCustomTaskAsync().AsTaskResultAsync();
}