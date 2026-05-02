using System;

public class PosisiKarakterGame
{
    public enum State { Jongkok, Berdiri, Tengkurap, Terbang }
    public enum Trigger { TombolW, TombolS, TombolX }

    private State currentState;

    public PosisiKarakterGame()
    {
        currentState = State.Berdiri;
    }

    public void RequestTransition(Trigger trigger)
    {
        State nextState = currentState;

        switch (currentState)
        {
            case State.Berdiri:
                if (trigger == Trigger.TombolS) nextState = State.Jongkok;
                else if (trigger == Trigger.TombolW)
                {
                    nextState = State.Terbang;
                    Console.WriteLine("posisi take off");
                }
                break;

            case State.Jongkok:
                if (trigger == Trigger.TombolW) nextState = State.Berdiri;
                else if (trigger == Trigger.TombolS) nextState = State.Tengkurap;
                break;

            case State.Tengkurap:
                if (trigger == Trigger.TombolW) nextState = State.Jongkok;
                break;

            case State.Terbang:
                if (trigger == Trigger.TombolS) nextState = State.Berdiri;
                else if (trigger == Trigger.TombolX)
                {
                    nextState = State.Jongkok;
                    // Logika NIM % 3 == 2
                    Console.WriteLine("posisi landing");
                }
                break;
        }

        currentState = nextState;
        if (trigger == Trigger.TombolW) Console.WriteLine("tombol arah atas ditekan");
        if (trigger == Trigger.TombolS) Console.WriteLine("tombol arah bawah ditekan");
    }
}