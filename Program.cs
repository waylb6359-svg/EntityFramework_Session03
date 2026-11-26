using EntityFramework_Session03.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace EntityFramework_Session03;
internal class Program
{
    private static void Main()
    {
        using var db = new AppDbContext();
        DbInitializer.DataSeed(db);
        AddInstructor(db, new Instructor { FullName = "Instructor Name", Email = "instructor@example.com", JoinedAt = DateTime.Today });
        AddCourse(db, 1, 3, new Course { Title = "Course Title", Price = 100m, Level = CourseLevel.Beginner });
        PublishCourse(db, 1);
        AddStudents(db);
        EnrollStudent(db, 1, 1);
        EnrollStudent(db, 2, 1);
        FindCourse(db, 1, "Course Title");
        FilterCourses(db, 0m, 1000m);
        PrintCategories(db, 1);
        PrintCourseRoster(db, 1);
        ChangePrice(db, 1, 120m);
        UpdateProgress(db, 1, 1, 100);
        Unenroll(db, 1, 1);
        TryDeleteCategory(db, 1);
        SafeDeleteCategory(db, 1);
        DeleteCourseWithEnrollments(db, 1);
    }

    private static void AddInstructor(AppDbContext db, Instructor item) { db.Instructors.Add(item); db.SaveChanges(); Console.WriteLine($"Instructor added. Id: {item.Id}"); }

    private static void AddCourse(AppDbContext db, int instructorId, int categoryId, Course item)
    {
        if (!db.Instructors.Any(x => x.Id == instructorId)) { Console.WriteLine("Instructor not found; course not added."); return; }
        if (!db.Categories.Any(x => x.Id == categoryId)) { Console.WriteLine("Category not found; course not added."); return; }
        item.InstructorId = instructorId; item.CategoryId = categoryId; db.Courses.Add(item); db.SaveChanges(); Console.WriteLine($"Course added. Id: {item.Id}");
    }

    private static void AddStudents(AppDbContext db)
    {
        var students = new[] {
            new Student { FullName = "Student One", Email = "student1@example.com", DateOfBirth = new DateTime(2000, 1, 1) },
            new Student { FullName = "Student Two", Email = "student2@example.com", DateOfBirth = new DateTime(2000, 1, 1) },
            new Student { FullName = "Student Three", Email = "student3@example.com", DateOfBirth = new DateTime(2000, 1, 1) }
        };
        db.Students.AddRange(students); db.SaveChanges(); Console.WriteLine("Students added: " + string.Join(", ", students.Select(x => x.Id)));
    }

    private static void EnrollStudent(AppDbContext db, int studentId, int courseId)
    {
        if (!db.Students.Any(x => x.Id == studentId)) { Console.WriteLine("Enrollment refused: student not found."); return; }
        var course = db.Courses.Find(courseId);
        if (course is null) { Console.WriteLine("Enrollment refused: course not found."); return; }
        if (!course.IsPublished) { Console.WriteLine("Enrollment refused: course is not published."); return; }
        if (db.Enrollments.Any(x => x.StudentId == studentId && x.CourseId == courseId)) { Console.WriteLine("Enrollment refused: already enrolled."); return; }
        db.Enrollments.Add(new Enrollment { StudentId = studentId, CourseId = courseId, EnrolledAt = DateTime.Today, Progress = 0, Status = EnrollmentStatus.Active });
        db.SaveChanges(); Console.WriteLine("Student enrolled.");
    }

    private static void FindCourse(AppDbContext db, int id, string title)
    {
        var byId = db.Courses.Find(id); Console.WriteLine(byId is null ? "Course not found." : $"Found by Id: {byId.Title}");
        var byTitle = db.Courses.FirstOrDefault(x => x.Title == title); Console.WriteLine(byTitle is null ? "Course not found." : $"Found by title: {byTitle.Title}");
    }

    private static void FilterCourses(AppDbContext db, decimal min, decimal max)
    {
        foreach (var c in db.Courses.Where(x => x.Price >= min && x.Price <= max).OrderByDescending(x => x.Price).Select(x => new { x.Title, x.Level, x.Price }))
            Console.WriteLine($"{c.Title} | {c.Level} | {c.Price}");
    }

    private static void PrintCategories(AppDbContext db, int parentId)
    {
        Console.WriteLine("Sub-categories:");
        foreach (var c in db.Categories.Where(x => x.ParentCategoryId == parentId)) Console.WriteLine(c.Name);
        Console.WriteLine("Top-level categories:");
        foreach (var c in db.Categories.Where(x => x.ParentCategoryId == null)) Console.WriteLine(c.Name);
    }

    private static void PrintCourseRoster(AppDbContext db, int courseId)
    {
        var ids = db.Enrollments.Where(x => x.CourseId == courseId).Select(x => x.StudentId).ToList();
        Console.WriteLine($"Enrolled students: {ids.Count}");
        foreach (var s in db.Students.Where(x => ids.Contains(x.Id))) Console.WriteLine(s.FullName);
    }

    private static void ChangePrice(AppDbContext db, int id, decimal price)
    {
        var c = db.Courses.Find(id); if (c is null) { Console.WriteLine("Course not found."); return; }
        c.Price = price; db.SaveChanges(); Console.WriteLine("Course price updated.");
    }

    private static void UpdateProgress(AppDbContext db, int studentId, int courseId, int progress)
    {
        if (progress < 0 || progress > 100) { Console.WriteLine("Progress must be between 0 and 100."); return; }
        var e = db.Enrollments.Find(studentId, courseId); if (e is null) { Console.WriteLine("Enrollment not found."); return; }
        e.Progress = progress; if (progress == 100) e.Status = EnrollmentStatus.Completed;
        db.SaveChanges(); Console.WriteLine("Enrollment progress updated.");
    }

    private static void PublishCourse(AppDbContext db, int id)
    {
        var c = db.Courses.Find(id); if (c is null) { Console.WriteLine("Course not found."); return; }
        c.IsPublished = true; c.PublishedAt = DateTime.Now; db.SaveChanges(); Console.WriteLine("Course published.");
    }

    private static void Unenroll(AppDbContext db, int studentId, int courseId)
    {
        var e = db.Enrollments.Find(studentId, courseId); if (e is null) { Console.WriteLine("Enrollment not found."); return; }
        db.Enrollments.Remove(e); db.SaveChanges(); Console.WriteLine("Enrollment deleted.");
    }

    private static void TryDeleteCategory(AppDbContext db, int id)
    {
        var c = db.Categories.Find(id); if (c is null) { Console.WriteLine("Category not found."); return; }
        db.Categories.Remove(c);
        try { db.SaveChanges(); Console.WriteLine("Category deleted."); }
        catch (DbUpdateException ex) { Console.WriteLine($"Category could not be deleted: {ex.GetBaseException().Message}"); }
    }

    private static void SafeDeleteCategory(AppDbContext db, int id)
    {
        var c = db.Categories.Find(id); if (c is null) { Console.WriteLine("Category not found."); return; }
        if (db.Categories.Any(x => x.ParentCategoryId == id)) { Console.WriteLine("Category cannot be deleted because it has sub-categories."); return; }
        db.Categories.Remove(c);
        try { db.SaveChanges(); Console.WriteLine("Category deleted."); }
        catch (DbUpdateException ex) { Console.WriteLine($"Category could not be deleted: {ex.GetBaseException().Message}"); }
    }

    private static void DeleteCourseWithEnrollments(AppDbContext db, int id)
    {
        var c = db.Courses.Find(id); if (c is null) { Console.WriteLine("Course not found."); return; }
        Console.WriteLine($"Enrollments before: {db.Enrollments.Count(x => x.CourseId == id)}");
        // The configured cascade delete removes the course's enrollment rows.
        db.Courses.Remove(c);
        try { db.SaveChanges(); Console.WriteLine($"Enrollments after: {db.Enrollments.Count(x => x.CourseId == id)}"); }
        catch (DbUpdateException ex) { Console.WriteLine($"Course could not be deleted: {ex.GetBaseException().Message}"); }
    }
}