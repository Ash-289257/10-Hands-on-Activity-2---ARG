namespace UserAccountNamespace
{
    class UserAccount
    {
        private string full_name;

        protected string user_name;
        protected string user_password;

        public UserAccount(
            string name,
            string uName,
            string password)
        {
            full_name = name;

            user_name = uName;

            user_password = password;
        }

        public virtual bool validateLogin(
            string uName,
            string password)
        {
            if (user_name == uName &&
                user_password == password)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string getFullName()
        {
            return full_name;
        }
    }
}
