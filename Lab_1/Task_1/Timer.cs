namespace Task_1
{
    class Timer

    {
        public int Interval;
        public TimerAction Action;
        private int counter = 0;

        public Timer(int interval, TimerAction action)
        {
            Interval = interval;
            Action = action;
        }

        public void Tick()
        {
            counter++;

            if (counter >= Interval)
            {
                Action.Invoke();
                counter = 0;
            }
        }
    }
}


