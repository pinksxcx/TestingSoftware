using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using CefSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using SafeExamBrowser.Browser.Handlers;
using SafeExamBrowser.Browser.Wrapper;
using SafeExamBrowser.Browser.Wrapper.Events;
using SafeExamBrowser.Logging.Contracts;
using BrowserSettings = SafeExamBrowser.Settings.Browser.BrowserSettings;

namespace SafeExamBrowser.Browser.UnitTests
{
    [TestClass]
    public class BrowserControlShortcutTests
    {
        [TestMethod]
        public void ReportsPressOrderBeforeBrowserHandlesInput()
        {
            var proxy = new ControlProxy();
            var browser = CreateBrowser(proxy);
            var received = new List<int>();

            browser.KeyPressed += (key, repeat) => received.Add(key);
            browser.Initialize();
            proxy.Send(KeyType.RawKeyDown, 'C');
            proxy.Send(KeyType.RawKeyDown, 'U');
            proxy.Send(KeyType.KeyUp, 'U');
            proxy.Send(KeyType.KeyUp, 'C');

            CollectionAssert.AreEqual(new[] { (int)'C', (int)'U' }, received);
        }

        [TestMethod]
        public void ReportsHeldKeyRepeatFlag()
        {
            var proxy = new ControlProxy();
            var browser = CreateBrowser(proxy);
            var repeats = new List<bool>();

            browser.KeyPressed += (key, repeat) => repeats.Add(repeat);
            browser.Initialize();
            proxy.Send(KeyType.RawKeyDown, 'T');
            proxy.Send(KeyType.RawKeyDown, 'T', 1 << 30);

            CollectionAssert.AreEqual(new[] { false, true }, repeats);
        }

        private static BrowserControl CreateBrowser(ControlProxy proxy)
        {
            var logger = Mock.Of<ILogger>();
            var clipboard = new Clipboard(logger, new BrowserSettings());

            return new BrowserControl(clipboard, (ICefSharpControl)proxy.GetTransparentProxy(), null, null,
                null, null, null, null, null, new KeyboardHandler(), logger, null, null);
        }

        private sealed class ControlProxy : RealProxy
        {
            private readonly Dictionary<string, Delegate> handlers = new Dictionary<string, Delegate>();

            internal ControlProxy() : base(typeof(ICefSharpControl))
            {
            }

            public override IMessage Invoke(IMessage message)
            {
                var call = (IMethodCallMessage)message;

                if (call.MethodName.StartsWith("add_", StringComparison.Ordinal))
                {
                    handlers.TryGetValue(call.MethodName, out var existing);
                    handlers[call.MethodName] = Delegate.Combine(existing, (Delegate)call.Args[0]);
                }

                var returnType = ((MethodInfo)call.MethodBase).ReturnType;
                var result = returnType.IsValueType && returnType != typeof(void) ? Activator.CreateInstance(returnType) : null;

                return new ReturnMessage(result, null, 0, call.LogicalCallContext, call);
            }

            internal void Send(KeyType type, int key, int nativeKey = 0)
            {
                var shortcut = false;
                var handler = (PreKeyEventHandler)handlers["add_PreKeyEvent"];

                handler(null, null, type, key, nativeKey, CefEventFlags.None, false, ref shortcut, new GenericEventArgs());
            }
        }
    }
}
