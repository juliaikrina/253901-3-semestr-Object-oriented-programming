using Microsoft.EntityFrameworkCore;
using SportWinFormsApp1.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace SportWinFormsApp1.Service
//{
//    internal class WorkoutIntervalService
//    {
//        private readonly WorkoutContext _context;

//        public WorkoutIntervalService(WorkoutContext context)
//        {
//            _context = context;
//        }

//        public void Add(WorkoutInterval workout)
//        {
//            _context.WorkoutIntervals.Add(workout);
//            _context.SaveChanges();
//        }
//        public List<WorkoutInterval> GetAll()
//        {
//            return _context.WorkoutIntervals.ToList();
//        }
//        public WorkoutInterval? GetById(int Id)
//        {
//            return _context.WorkoutIntervals
                
//                .FirstOrDefault(x => x.Id == Id);
//        }
//    }
//}
