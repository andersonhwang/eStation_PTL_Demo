using System;
using System.Threading;
using System.Windows.Threading;

namespace eStation_PTL_Demo.Helper
{
    public class DispatcherThrottle
    {
        private readonly Dispatcher _dispatcher;
        private readonly int _intervalMs;

        private readonly object _lock = new object();
        private bool _pending = false;
        private DateTime _lastInvokeTime = DateTime.MinValue;

        public DispatcherThrottle(Dispatcher dispatcher, int intervalMs = 50)
        {
            _dispatcher = dispatcher;
            _intervalMs = intervalMs;
        }

        public void Invoke(Action action)
        {
            lock (_lock)
            {
                // 如果上次执行后，时间已超过间隔，就立即执行
                var now = DateTime.UtcNow;
                if ((now - _lastInvokeTime).TotalMilliseconds >= _intervalMs)
                {
                    _lastInvokeTime = now;
                    _dispatcher.BeginInvoke(action);
                    return;
                }

                // 否则标记为 pending（等下一个周期再执行）
                if (!_pending)
                {
                    _pending = true;
                    var delay = _intervalMs - (int)(now - _lastInvokeTime).TotalMilliseconds;

                    // 启动延迟任务
                    _ = TaskDelayAndInvoke(delay, action);
                }
            }
        }

        private async Task TaskDelayAndInvoke(int delayMs, Action action)
        {
            await Task.Delay(delayMs);

            lock (_lock)
            {
                // 待处理标志恢复
                _pending = false;
                _lastInvokeTime = DateTime.UtcNow;
            }

            // 在 UI 线程执行
            _dispatcher.BeginInvoke(action);
        }
    }
}
