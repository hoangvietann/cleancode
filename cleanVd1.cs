// Chương trình quản lý trường học cực kỳ BAD CODE
// Lưu ý: code này chỉ để sinh viên phân tích, KHÔNG nên dùng thật
// Tất cả dữ liệu lưu trữ trong ArrayList<String> dạng "id|name|field1|field2|..."

import java.util.*;


// ===== Entity Classes =====
class Student {
    String id;
    String name;
    int age;
    double gpa;

    public Student(String id, String name, int age, double gpa) {
        this.id = id;
        this.name = name;
        this.age = age;
        this.gpa = gpa;
    }

    @Override
    public String toString() {
        return String.format("ID:%s | Name:%s | Age:%d | GPA:%.2f", id, name, age, gpa);
    }
}

class Teacher {
    String id;
    String name;
    String major;

    public Teacher(String id, String name, String major) {
        this.id = id;
        this.name = name;
        this.major = major;
    }

    @Override
    public String toString() {
        return String.format("ID:%s | Name:%s | Major:%s", id, name, major);
    }
}

class Course {
    String id;
    String name;
    int credits;

    public Course(String id, String name, int credits) {
        this.id = id;
        this.name = name;
        this.credits = credits;
    }

    @Override
    public String toString() {
        return String.format("ID:%s | Name:%s | Credits:%d", id, name, credits);
    }
}

class Enrollment {
    String studentId;
    String courseId;

    public Enrollment(String studentId, String courseId) {
        this.studentId = studentId;
        this.courseId = courseId;
    }
}

class Grade {
    String studentId;
    String courseId;
    double score;

    public Grade(String studentId, String courseId, double score) {
        this.studentId = studentId;
        this.courseId = courseId;
        this.score = score;
    }
}

// ===== Service Layer =====
class StudentService {
    private List<Student> students = new ArrayList<>();

    public void add(Student s) { students.add(s); }
    public void remove(String id) { students.removeIf(s -> s.id.equals(id)); }
    public Student findById(String id) { return students.stream().filter(s -> s.id.equals(id)).findFirst().orElse(null); }
    public List<Student> findAll() { return students; }
    public List<Student> findByName(String name) {
        return students.stream().filter(s -> s.name.equalsIgnoreCase(name)).toList();
    }
    public List<Student> findExcellent() {
        return students.stream().filter(s -> s.gpa > 8.0).toList();
    }
    public void sortByName() { students.sort(Comparator.comparing(s -> s.name)); }
    public void sortByGpa() { students.sort(Comparator.comparingDouble(s -> -s.gpa)); }
}

class TeacherService {
    private List<Teacher> teachers = new ArrayList<>();
    public void add(Teacher t) { teachers.add(t); }
    public void remove(String id) { teachers.removeIf(t -> t.id.equals(id)); }
    public List<Teacher> findAll() { return teachers; }
}

class CourseService {
    private List<Course> courses = new ArrayList<>();
    public void add(Course c) { courses.add(c); }
    public void remove(String id) { courses.removeIf(c -> c.id.equals(id)); }
    public List<Course> findAll() { return courses; }
}

class EnrollmentService {
    private List<Enrollment> enrollments = new ArrayList<>();
    public void add(Enrollment e) { enrollments.add(e); }
    public void remove(String sid, String cid) {
        enrollments.removeIf(e -> e.studentId.equals(sid) && e.courseId.equals(cid));
    }
    public List<Enrollment> findAll() { return enrollments; }
}

class GradeService {
    private List<Grade> grades = new ArrayList<>();
    public void add(Grade g) { grades.add(g); }
    public void update(String sid, String cid, double score) {
        for (Grade g : grades) {
            if (g.studentId.equals(sid) && g.courseId.equals(cid)) {
                g.score = score;
                return;
            }
        }
    }
    public List<Grade> findAll() { return grades; }
    public Optional<Grade> find(String sid, String cid) {
        return grades.stream().filter(g -> g.studentId.equals(sid) && g.courseId.equals(cid)).findFirst();
    }
}

// ===== Main Program =====
public class CleanSchoolProgram {
    private static Scanner sc = new Scanner(System.in);

    public static void main(String[] args) {
        StudentService studentService = new StudentService();
        TeacherService teacherService = new TeacherService();
        CourseService courseService = new CourseService();
        EnrollmentService enrollmentService = new EnrollmentService();
        GradeService gradeService = new GradeService();

        int menu = 0;
        while (menu != 99) {
            System.out.println("============= MENU CHINH =============");
            System.out.println("1. Quan ly Sinh vien");
            System.out.println("2. Quan ly Giao vien");
            System.out.println("3. Quan ly Mon hoc");
            System.out.println("4. Quan ly Dang ky hoc");
            System.out.println("5. Quan ly Diem");
            System.out.println("6. Bao cao tong hop");
            System.out.println("99. Thoat");
            System.out.print("Nhap lua chon: ");
            menu = Integer.parseInt(sc.nextLine());

            switch (menu) {
                case 1 -> manageStudents(studentService);
                case 2 -> manageTeachers(teacherService);
                case 3 -> manageCourses(courseService);
                case 4 -> manageEnrollments(enrollmentService);
                case 5 -> manageGrades(gradeService);
                case 6 -> report(studentService, courseService, enrollmentService, gradeService);
            }
        }
    }

    private static void manageStudents(StudentService service) {
        int smenu = 0;
        while (smenu != 9) {
            System.out.println("--- QUAN LY SINH VIEN ---");
            System.out.println("1. Them SV");
            System.out.println("2. Xoa SV");
            System.out.println("3. Hien thi tat ca SV");
            System.out.println("4. Tim SV theo ten");
            System.out.println("5. Tim SV GPA > 8");
            System.out.println("6. Sap xep theo ten");
            System.out.println("7. Sap xep theo GPA");
            System.out.println("9. Quay lai");
            smenu = Integer.parseInt(sc.nextLine());

            switch (smenu) {
                case 1 -> {
                    System.out.print("ID: "); String id = sc.nextLine();
                    System.out.print("Name: "); String name = sc.nextLine();
                    System.out.print("Age: "); int age = Integer.parseInt(sc.nextLine());
                    System.out.print("GPA: "); double gpa = Double.parseDouble(sc.nextLine());
                    service.add(new Student(id, name, age, gpa));
                }
                case 2 -> {
                    System.out.print("Nhap ID can xoa: "); service.remove(sc.nextLine());
                }
                case 3 -> service.findAll().forEach(System.out::println);
                case 4 -> {
                    System.out.print("Nhap ten: "); service.findByName(sc.nextLine()).forEach(System.out::println);
                }
                case 5 -> service.findExcellent().forEach(System.out::println);
                case 6 -> { service.sortByName(); System.out.println("Da sap xep theo ten."); }
                case 7 -> { service.sortByGpa(); System.out.println("Da sap xep theo GPA."); }
            }
        }
    }

    private static void manageTeachers(TeacherService service) {
        int tmenu = 0;
        while (tmenu != 9) {
            System.out.println("--- QUAN LY GIAO VIEN ---");
            System.out.println("1. Them GV");
            System.out.println("2. Xoa GV");
            System.out.println("3. Hien thi GV");
            System.out.println("9. Quay lai");
            tmenu = Integer.parseInt(sc.nextLine());

            switch (tmenu) {
                case 1 -> {
                    System.out.print("ID: "); String id = sc.nextLine();
                    System.out.print("Name: "); String name = sc.nextLine();
                    System.out.print("Major: "); String major = sc.nextLine();
                    service.add(new Teacher(id, name, major));
                }
                case 2 -> {
                    System.out.print("Nhap ID can xoa: "); service.remove(sc.nextLine());
                }
                case 3 -> service.findAll().forEach(System.out::println);
            }
        }
    }

    private static void manageCourses(CourseService service) {
        int cmenu = 0;
        while (cmenu != 9) {
            System.out.println("--- QUAN LY MON HOC ---");
            System.out.println("1. Them MH");
            System.out.println("2. Xoa MH");
            System.out.println("3. Hien thi MH");
            System.out.println("9. Quay lai");
            cmenu = Integer.parseInt(sc.nextLine());

            switch (cmenu) {
                case 1 -> {
                    System.out.print("ID: "); String id = sc.nextLine();
                    System.out.print("Name: "); String name = sc.nextLine();
                    System.out.print("Credits: "); int credits = Integer.parseInt(sc.nextLine());
                    service.add(new Course(id, name, credits));
                }
                case 2 -> {
                    System.out.print("Nhap ID can xoa: "); service.remove(sc.nextLine());
                }
                case 3 -> service.findAll().forEach(System.out::println);
            }
        }
    }

    private static void manageEnrollments(EnrollmentService service) {
        int emenu = 0;
        while (emenu != 9) {
            System.out.println("--- QUAN LY DANG KY HOC ---");
            System.out.println("1. Dang ky mon hoc");
            System.out.println("2. Huy dang ky");
            System.out.println("3. Xem tat ca dang ky");
            System.out.println("9. Quay lai");
            emenu = Integer.parseInt(sc.nextLine());

            switch (emenu) {
                case 1 -> {
                    System.out.print("ID SV: "); String sid = sc.nextLine();
                    System.out.print("ID MH: "); String cid = sc.nextLine();
                    service.add(new Enrollment(sid, cid));
                }
                case 2 -> {
                    System.out.print("ID SV: "); String sid = sc.nextLine();
                    System.out.print("ID MH: "); String cid = sc.nextLine();
                    service.remove(sid, cid);
                }
                case 3 -> service.findAll().forEach(e -> System.out.println(e.studentId + " -> " + e.courseId));
            }
        }
    }

    private static void manageGrades(GradeService service) {
        int gmenu = 0;
        while (gmenu != 9) {
            System.out.println("--- QUAN LY DIEM ---");
            System.out.println("1. Nhap diem");
            System.out.println("2. Cap nhat diem");
            System.out.println("3. Hien thi diem");
            System.out.println("9. Quay lai");
            gmenu = Integer.parseInt(sc.nextLine());

            switch (gmenu) {
                case 1 -> {
                    System.out.print("ID SV: "); String sid = sc.nextLine();
                    System.out.print("ID MH: "); String cid = sc.nextLine();
                    System.out.print("Diem: "); double d = Double.parseDouble(sc.nextLine());
                    service.add(new Grade(sid, cid, d));
                }
                case 2 -> {
                    System.out.print("ID SV: "); String sid = sc.nextLine();
                    System.out.print("ID MH: "); String cid = sc.nextLine();
                    System.out.print("Diem moi: "); double d = Double.parseDouble(sc.nextLine());
                    service.update(sid, cid, d);
                }
                case 3 -> service.findAll().forEach(g -> 
                    System.out.println("SV:" + g.studentId + " MH:" + g.courseId + " Diem:" + g.score));
            }
        }
    }

    private static void report(StudentService ss, CourseService cs, EnrollmentService es, GradeService gs) {
        System.out.println("=== BAO CAO ===");
        for (Student s : ss.findAll()) {
            System.out.println("Sinh vien: " + s.name);
            for (Enrollment e : es.findAll()) {
                if (e.studentId.equals(s.id)) {
                    for (Course c : cs.findAll()) {
                        if (c.id.equals(e.courseId)) {
                            String gradeStr = gs.find(s.id, c.id)
                                                .map(g -> " | Diem: " + g.score)
                                                .orElse("");
                            System.out.println(" - Mon hoc: " + c.name + gradeStr);
                        }
                    }
                }
            }
        }
    }
}