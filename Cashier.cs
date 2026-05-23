namespace UserAccountNamespace
{
    class Cashier : UserAccount
    {
        private string department;

        public Cashier(
            string name,
            string departmentName,
            string uName,
            string password)
            : base(name, uName, password)
        {
            department = departmentName;
        }

        public string getDepartment()
        {
            return department;
        }
    }
}
