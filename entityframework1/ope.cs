using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace entityframework1
{
    public class ope
    {
       public void addstudents()
        {
            hopeEntities entities = new hopeEntities();
            student obj = new student();
            obj.fname = "omar";
            obj.lname = "ahmad";
            obj.email = "omarahmad@gmail.com";
            entities.students.Add(obj);
            entities.SaveChanges();
        }
        public void updatestudent()
        {
            hopeEntities entities = new hopeEntities();
            student obj = new student();
            obj = entities.students.Where(x => x.fname=="tasneem").FirstOrDefault();
           // if (obj != null)
            {
                obj.fname = "Test";
                entities.SaveChanges();
            }
            //else { }
        }
        public void deletestudent()
        {
            hopeEntities entities = new hopeEntities();
            student obj = new student();
            obj = entities.students.Where(x => x.id == 15).FirstOrDefault();
            obj.isdelete = true;
            entities.SaveChanges();
        }
        public void select()
        {
            hopeEntities entities = new hopeEntities();
            List<student> lststudent = new List<student>();
            lststudent = entities.students.ToList();
            string b = lststudent[0].country.countrryname;
            List<student> lststudent_one = new List<student>();
            lststudent_one = (from x in entities.students.ToList()
                              select new student
                              {
                                  fname = x.fname,
                                  lname = x.lname
                              }).ToList();
            var lst_two = (from x in entities.students.ToList()
                           join y in entities.countries.ToList() on x.countryid equals y.countryid
                           select new
                           {
                               fname=x.fname,
                               lname=x.lname,
                               countryname=y.countrryname

                           }
                         ).ToList();

            var lst_three = (from x in entities.students.Include(x => x.country).ToList()
                             select new
                             {
                                 fname = x.fname,
                                 lname = x.lname,
                                 countryname = x.country != null ? x.country.countrryname : " "
                             }).ToList();
            List<student> lstmarks = entities.students.ToList();
            int result = 0;
            foreach(student item in lstmarks)
            {
                result = result + item.marks.Value;
            }
            double bb = result / lstmarks.Count;
        }
    }
}
;