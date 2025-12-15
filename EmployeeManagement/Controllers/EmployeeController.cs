using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmpDbContext db;

        public EmployeeController(EmpDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            var empList = from e in db.Employees
                          join d in db.Departments on e.DeptId equals d.DeptId into Dept
                          from d in Dept.DefaultIfEmpty()
                          select new Employee
                          {
                              EmpId = e.EmpId,
                              EmpName = e.EmpName,
                              Age = e.Age,
                              Gender = e.Gender,
                              Mobile = e.Mobile,
                              Salary = e.Salary,
                              DeptId = e.DeptId,
                              Department = d == null ? "" : d.Name
                          };
            return View(empList.ToList());
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Department = await db.Departments.ToListAsync();
            return View();
        }
        public async Task<IActionResult>Details(int id)
        {
            var emp = await db.Employees.FindAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            var dept = await db.Departments.FindAsync(emp.DeptId);
            emp.Department = dept == null ? "" : dept.Name;
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee emp)
        {
            ModelState.Remove("EmpId");
            if (ModelState.IsValid)
            {
                if (emp.EmpId == 0)
                {
                    db.Employees.Add(emp);
                }
                else
                {
                    db.Entry(emp).State = EntityState.Modified;
                }
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Department = await db.Departments.ToListAsync();
            return View("Create", emp);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var emp = await db.Employees.FindAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            ViewBag.Department = await db.Departments.ToListAsync();
            return View("Create", emp);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                if (emp.EmpId == 0)
                {
                    db.Employees.Add(emp);
                }
                else
                {
                    db.Entry(emp).State = EntityState.Modified;
                }
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.Department = await db.Departments.ToListAsync();
            return View("Create", emp);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var emp = await db.Employees.FindAsync(id);
            if (emp == null)
            {
                return NotFound();
            }
            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var emp = await db.Employees.FindAsync(id);
            db.Employees.Remove(emp);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
