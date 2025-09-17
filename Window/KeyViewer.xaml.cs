using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;


namespace KoishiKeys_WPF
{
    /// <summary>
    /// KeyViewer.xaml 的交互逻辑
    /// </summary>
    /// 
    public partial class KeyViewer : System.Windows.Window
    {
       
        private DispatcherTimer _keyPressCheck;
        private DispatcherTimer _returnCD;
        public KeyViewer()
        {
            InitializeComponent();
            //循环
            _keyPressCheck = new DispatcherTimer();
            _keyPressCheck.Interval = TimeSpan.FromTicks(1);
            _keyPressCheck.Tick += _keyPressCheck_Tick;
            _keyPressCheck.Start();
            //CDTimer
            _returnCD = new DispatcherTimer();
            _returnCD.Interval = TimeSpan.FromSeconds(0.5);
            _returnCD.Tick += _returnCD_Tick;

            //声音播放器
            

        }

        private void _returnCD_Tick(object? sender, EventArgs e)
        {
            img.Source = new BitmapImage(new Uri("pack://siteoforigin:,,,/assets/koishi/Image/none.png", UriKind.Absolute));
        }

        private void _keyPressCheck_Tick(object? sender, EventArgs e)
        {
            if(Hooook.KeyPress=="W")
            {
                PressUp();
            }
            if (Hooook.KeyPress == "S")
            {
                PressDown();
            }
            if (Hooook.KeyPress == "A")
            {
                PressLeft();
            }
            if (Hooook.KeyPress == "D")
            {
                PressRight();
            }
            //方向键
            if (Hooook.KeyPress == "UP")
            {
                PressUp();
            }
            if (Hooook.KeyPress == "DOWN")
            {
                PressDown();
            }
            if (Hooook.KeyPress == "LEFT")
            {
                PressLeft();
            }
            if (Hooook.KeyPress == "RIGHT")
            {
                PressRight();
            }

        }
        #region 上下左右
        private void PressUp()
        {
            img.Source = new BitmapImage(new Uri("pack://siteoforigin:,,,/assets/koishi/Image/up.png", UriKind.Absolute));
            Hooook.KeyPress = "";
            _returnCD.Stop();
            _returnCD.Start();
            SoundPlayer soundPlayer = new SoundPlayer();
            soundPlayer.SoundLocation = @".\assets\koishi\Audio\up.wav";
            soundPlayer.Play();
        }

        private void PressDown()
        {
            img.Source = new BitmapImage(new Uri("pack://siteoforigin:,,,/assets/koishi/Image/down.png", UriKind.Absolute));
            Hooook.KeyPress = "";
            _returnCD.Stop();
            _returnCD.Start();
            SoundPlayer soundPlayer = new SoundPlayer();
            soundPlayer.SoundLocation = @".\assets\koishi\Audio\down.wav";
            soundPlayer.Play();
        }

        private void PressLeft()
        {
            img.Source = new BitmapImage(new Uri("pack://siteoforigin:,,,/assets/koishi/Image/left.png", UriKind.Absolute));
            Hooook.KeyPress = "";
            _returnCD.Stop();
            _returnCD.Start();
            SoundPlayer soundPlayer = new SoundPlayer();
            soundPlayer.SoundLocation = @".\assets\koishi\Audio\left.wav";
            soundPlayer.Play();
        }

        private void PressRight()
        {
            img.Source = new BitmapImage(new Uri("pack://siteoforigin:,,,/assets/koishi/Image/right.png", UriKind.Absolute));
            Hooook.KeyPress = "";
            _returnCD.Stop();
            _returnCD.Start();
            SoundPlayer soundPlayer = new SoundPlayer();
            soundPlayer.SoundLocation = @".\assets\koishi\Audio\right.wav";
            soundPlayer.Play();
        }
        #endregion

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Hooook.Hook_Start();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Hooook.Hook_Clear();
        }

        private void Window_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }
    }
}
