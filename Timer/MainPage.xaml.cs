using Timer.Custom;

namespace Timer;

public partial class MainPage : ContentPage
{
    private TimerLogic oTimerLogic;
    private bool isRunning = false;
    
    public MainPage()
    {
        InitializeComponent();
        oTimerLogic = new TimerLogic();
    }

    private void Start_OnClicked(object sender, EventArgs e)
    {
        btnStart.IsEnabled = false;
        btnStop.IsEnabled = true;
        isRunning = true;
        
        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (isRunning)
            {
                oTimerLogic.SetTickCount();
                lblDisplay.Text = oTimerLogic.GetFormattedString();
            }
            return isRunning;
            
        } );
    }
    private void Stop_OnClicked(object sender, EventArgs e)
    {
        btnStart.IsEnabled = true;
        btnStop.IsEnabled = false;
        isRunning = false;
    }

    private void Reset_OnClicked(object sender, EventArgs e)
    {
        oTimerLogic.Reset();
        lblDisplay.Text = oTimerLogic.GetFormattedString();
        
    }
}