namespace LogicLayer.Container
{
    public class Employee
    {
        private int id;
        private string name;
        private string email;

        public Employee(int _id, string _name, string _email)
        {
            id = _id;
            name = _name;
            email = _email;
        }

        public int Id 
        { 
            get { return id; }
            set { id = value; } 
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public override string ToString()
        {
            return $"Id: {id}, Name: {name}, Email: {email}";
        }
    }
}