using hospital_2.data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace hospital_2.Controllers
{
    [Route("api/[Controller]")]
    public class AppointmentController : Controller
    {
        private readonly identity identity;
        private readonly IConfiguration configuration;

        public AppointmentController(identity identity , IConfiguration configuration)
        {
            this.identity = identity;
            this.configuration = configuration;
        }


        [HttpGet("GetDoctor")]
        public IActionResult GetDoctor(int id)
        {
            if(id == 0)
            {
                return BadRequest(new
                {
                   msg = "id required , send id in params"
                });
            }
            SqlConnection con = new SqlConnection(configuration.GetConnectionString("dbserver"));
            SqlCommand cmd = new SqlCommand("dbo.getDoctor",con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sql = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            sql.Fill(ds);

            var value = ds.Tables[0];

            return Ok( new
            {
                status = 200,
                value
            });
        }

        [HttpGet("GetFreeDoctor")]
        public IActionResult GetFreeDoctor(DateOnly date)
        {
            var doctors = identity.Doctors.Where(doctor => !identity.Appointments.Any(appointment =>
                                appointment.DoctorID == doctor.DoctorID && appointment.AppointmentDate == date));
            return Ok(new
            {
                status = 200,
                doctors
            });
        }

        [HttpPost("UpdateAppointment")]
        public IActionResult UpdateAppointment([FromBody] dynamic payload)
        {
            if(payload == null)
            {
                return BadRequest(new
                {
                    msg = "id required , send id in body"
                });
            }
            int id = payload.id;

            var Appointment = identity.Appointments.FirstOrDefault(a => a.AppointmentID == id);
            if (Appointment == null)
            {
                return BadRequest(new
                {
                    msg = "No appointment with this specific ID"
                });
            }
            Appointment.Status = "Completed";
            identity.SaveChanges();

            return Ok(new
            {
                status = 200,
                msg = "Appointment updated successfull",
                Appointment
            });
        }
        [HttpPost("InsertSp")]
        public IActionResult InsertSp([FromBody] dynamic payload)
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
            SqlConnection con = new SqlConnection(configuration.GetConnectionString("dbserver"));
            SqlCommand cmd = new SqlCommand("dbo.appoint", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@json", json);
            SqlDataAdapter sql = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            sql.Fill(ds);

            var value = ds.Tables[0];

            return Ok(new
            {
                status = 200,
                value
            });
        }

        [HttpGet("GetDoctorsql")]
        public IActionResult GetDoctorsql(int id)
        {
            var 
            return Ok();
        }

        // GET: AppointmentController
        public ActionResult Index()
        {
            return View();
        }

        // GET: AppointmentController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: AppointmentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AppointmentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AppointmentController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AppointmentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AppointmentController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AppointmentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
