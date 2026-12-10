using System;
using System.Collections.Generic;
using System.Text;

namespace canteen_table_booking_demo
{
    public class user
    {
        
            string username;
            string password;

            public user(string username, string password)
            {
                this.username = username;
                this.password = password;
            }

            public bool check(string user, string pass)
            {
                if (user == username && pass == password)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        public string Getusername()
        {
            return username;
        }
    }
}
