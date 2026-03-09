using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using SysTask.ThreadLifecycleManager.Sources.Infrastructure;

namespace SysTask.ThreadLifecycleManager.Sources
{
    public partial class MainWindow : Window
    {
        private CancellationTokenSource _primeCts;
        private readonly ManualResetEventSlim _primePauseEvent = new ManualResetEventSlim(true);

        private CancellationTokenSource _fibCts;
        private readonly ManualResetEventSlim _fibPauseEvent = new ManualResetEventSlim(true);

        public MainWindow() => InitializeComponent();

        private void StartPrime_Click(object sender, RoutedEventArgs e)
        {
            if (_primeCts != null) return;
            _primeCts = new CancellationTokenSource();

            int start = int.TryParse(PrimeStartInput.Text, out int s) ? s : 2;
            int? end = int.TryParse(PrimeEndInput.Text, out int res) ? res : null;

            var token = _primeCts.Token;

            Task.Run(() => {
                try
                {
                    foreach (var num in NumberGenerators.GetPrimes(start, end, token, _primePauseEvent))
                    {
                        Dispatcher.Invoke(() => PrimeListBox.Items.Add(num));
                        Thread.Sleep(200);
                    }
                }
                catch (OperationCanceledException) { }
            }, token);
        }

        private void StopPrime_Click(object sender, RoutedEventArgs e)
        {
            _primeCts?.Cancel();
            _primeCts = null;
        }

        private void PausePrime_Click(object sender, RoutedEventArgs e) => _primePauseEvent.Reset();
        private void ResumePrime_Click(object sender, RoutedEventArgs e) => _primePauseEvent.Set();

        private void RestartPrime_Click(object sender, RoutedEventArgs e)
        {
            StopPrime_Click(null, null);
            PrimeListBox.Items.Clear();
            StartPrime_Click(null, null);
        }

        private void StartFib_Click(object sender, RoutedEventArgs e)
        {
            if (_fibCts != null) return;
            _fibCts = new CancellationTokenSource();

            int? count = int.TryParse(FibCountInput.Text, out int res) ? res : null;
            var token = _fibCts.Token;

            Task.Run(() => {
                try
                {
                    foreach (var num in NumberGenerators.GetFibonacci(count, token, _fibPauseEvent))
                    {
                        Dispatcher.Invoke(() => FibListBox.Items.Add(num));
                        Thread.Sleep(200);
                    }
                }
                catch (OperationCanceledException) { }
            }, token);
        }

        private void StopFib_Click(object sender, RoutedEventArgs e)
        {
            _fibCts?.Cancel();
            _fibCts = null;
        }

        private void PauseFib_Click(object sender, RoutedEventArgs e) => _fibPauseEvent.Reset();
        private void ResumeFib_Click(object sender, RoutedEventArgs e) => _fibPauseEvent.Set();

        private void RestartFib_Click(object sender, RoutedEventArgs e)
        {
            StopFib_Click(null, null);
            FibListBox.Items.Clear();
            StartFib_Click(null, null);
        }
    }
}


