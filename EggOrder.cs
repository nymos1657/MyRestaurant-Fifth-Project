using MyRes.Enums;
using System;

namespace MyRes
{
    public class EggOrder : Order, IMenuItem, IDisposable
    {
        public EggOrder() : base("Egg", 1) { }
        public EggOrder(int quantity) : base("Egg", quantity) { }
        public void Crack() { }
        public override void Cook() { }
        public override void Serve() { }
        public void DiscardShell() { }
        public void Dispose() { }
    }
}
