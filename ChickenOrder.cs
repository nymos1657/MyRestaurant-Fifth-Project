using MyRes.Enums;

namespace MyRes
{
    public class ChickenOrder : Order, IMenuItem
    {
        public ChickenOrder(int quantity) : base("Chicken", quantity) { }
        public ChickenOrder() : base("Chicken", 1) { }

        public override void Obtain() { }

        public void CutUp() { }

        public override void Cook() { }

        public override void Serve(){ }
    }
}
