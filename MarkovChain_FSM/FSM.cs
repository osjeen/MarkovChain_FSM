using System;

public class FS_Machine
{
    public enum State
    {
        Idle,Roam,Chase
    }

    protected State curr_state=State.Idle;

    public State view=>curr_state;

    public class Idle : IState
    {
        public void Enter()
        {
            Console.WriteLine("Idle..");
        }
    }
    public class Roam : IState
    {
        public void Enter()
        {
            
            Console.WriteLine("Roam..");
        }
    }
    public class Chase : IState
    {
        public void Enter()
        {
            
            Console.WriteLine("Chase..");
        }
    }

    protected System.Collections.Generic.Dictionary<State, IState> StateMap = new()
    {
        {State.Idle,new Idle()},
        {State.Chase,new Chase()},
        {State.Roam,new Roam()}
    }; 

    public virtual void DoTransition(int x)
    {
        //plus saturate

        int next_state=((int)curr_state)+x;
        if(next_state>=3)next_state=2;

        if(next_state!=(int)curr_state){
            curr_state=(State)next_state;
            StateMap[curr_state].Enter();
        }
    }
}

public class Markov : FS_Machine
{
    float[,] Transition=
    new float [3,3]{
        {2,2,2},
        {1,1,1},
        {1,1,1}
    };

    public override void DoTransition(int x)
    {
        if(x==0)return;

        int i=(int)curr_state;
        int next_i=Softmax.Sample(Softmax.Calculate(
            Transition.GetRow(i)
        ));

        if(next_i!=i){
            curr_state=(State)next_i;
            Console.Write("Markov:");
            StateMap[curr_state].Enter();
        }
    }
}