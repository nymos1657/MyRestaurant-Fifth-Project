namespace MyRes.Enums
{

    public abstract class MenuItem
    {
        public string Name { get; protected set; }

        public virtual void Obtain() { }            

        public abstract void Serve();  
    }

    public interface IMenuItem
    {
        string Name { get; }
        void Obtain();
        void Serve();
    }

}
