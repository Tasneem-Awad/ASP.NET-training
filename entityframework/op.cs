using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace entityframework
{
    public class op
    {
        public void addnewstudent()
        {
            hopejuly2025Entities1 entities = new hopejuly2025Entities1();
            student obj = new student();
            //obj.id = 14;
            obj.fname = "ahmad";
            obj.lname = "ahmad";
            obj.dateofbirth = DateTime.Now;
            obj.countryid = 2;
            obj.email = "ahmadahmad11";
            obj.gender = true;

            entities.students.Add(obj);
            entities.SaveChanges();
          
        }
       
        
    }
}

