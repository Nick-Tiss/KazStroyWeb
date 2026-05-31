using System.ComponentModel.DataAnnotations;

namespace KazStroyWeb.Models
{
    public class LoginViewModel
    {
        public string Login
        {
            get;
            set;
        } = "";



        public string Password
        {
            get;
            set;
        } = "";
    }
}