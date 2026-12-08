using NUnit.Framework;
using StudentGrades;

namespace StudentGrades.Tests;

[TestFixture]
public class GradeServiceTests
{
    // Примерен тест: служи само за проверка на настройката.
    [Test]
    public void IsPassing_AverageFour_ReturnsTrue()
    {
        var service = new GradeService();

        bool result = service.IsPassing(4.0);

        Assert.That(result, Is.True);
    }

    // Добавете тук своите тестове за четирите метода.
    // Използвайте [Test], [TestCase], Assert.That и Assert.Throws.
    [Test]
    public void CheckCalculateAverageOne()
    {
        var service = new GradeService();
        int[] grades = { 2, 3, 6 };
        var result = service.CalculateAverage(grades);
        Assert.That(result, Is.EqualTo(11.0 / 3.0).Within(1e-10));
    }
    [Test]
    public void CheckCalculateAverageTwo()
    {
        var service = new GradeService();
        int[] grades = { 4, 4, 4 };
        var result = service.CalculateAverage(grades);
        Assert.That(result, Is.EqualTo(4.0));
    }
    [Test]
    public void CheckCalculateAverageNull()
    {
        var service = new GradeService();
        int[] grades = null;
        Assert.Throws<NullReferenceException>(()=>service.CalculateAverage(grades));
    }
    [Test]
    public void CheckCalculateAverageEmpty()
    {
        var service = new GradeService();
        int[] grades = {};
        Assert.Throws<ArgumentNullException>(() => service.CalculateAverage(grades));
    }
    [TestCase(2.99, false)]
    [TestCase(3.00, true)]
    [TestCase(3.01, true)]
    public void CheckIsPassingBorder(double average, bool result)
    {
        var service = new GradeService();
        var actual = service.IsPassing(average);
        Assert.That(actual, Is.EqualTo(result));
    }

    [Test]
    public void CheckGetHighestGradeOne()
    {
        var service = new GradeService();
        int[] grades = { 3,5,6 };
        var result = service.GetHighestGrade(grades);
        Assert.That(result, Is.EqualTo(6));
    }

    [Test]
    public void CheckGetHighestGradeTwo()
    {
        var service = new GradeService();
        int[] grades = { 6,4,3 };
        var result = service.GetHighestGrade(grades);
        Assert.That(result, Is.EqualTo(6));
    }
    [Test]
    public void CheckGetHighestGradeThree()
    {
        var service = new GradeService();
        int[] grades = {4};
        var result = service.GetHighestGrade(grades);
        Assert.That(result, Is.EqualTo(4));
    }
    [Test]
    public void CheckGetHighestGradeNull()
    {
        var service = new GradeService();
        int[] grades = null;
        Assert.Throws<NullReferenceException>(() => service.GetHighestGrade(grades));
    }
    [Test]
    public void CheckGetHighestGradeEmpty()
    {
        var service = new GradeService();
        int[] grades = { };
        Assert.Throws<ArgumentNullException>(() => service.GetHighestGrade(grades));
    }
    [Test]
    public void CheckCountExcellentOne()
    {
        var service = new GradeService();
        int[] grades = {6,4,5,6};
        var result = service.CountExcellent(grades);
        Assert.That(result, Is.EqualTo(2));
    }
    [Test]
    public void CheckCountExcellentTwo()
    {
        var service = new GradeService();
        int[] grades = { 5,5 };
        var result = service.CountExcellent(grades);
        Assert.That(result, Is.EqualTo(0));
    }
    [Test]
    public void CheckCountExcellentThree()
    {
        var service = new GradeService();
        int[] grades = {2,3,4 };
        var result = service.CountExcellent(grades);
        Assert.That(result, Is.EqualTo(0));
    }
    [Test]
    public void CheckCountExcellentZero()
    {
        var service = new GradeService();
        int[] grades = { 0 };
        var result = service.CountExcellent(grades);
        Assert.That(result, Is.EqualTo(0));
    }
    [Test]
    public void CheckCountExcellentNull()
    {
        var service = new GradeService();
        int[] grades = null;
        Assert.Throws<NullReferenceException>(() => service.CountExcellent(grades));
    }
    [Test]
    public void CheckCountExcellentEmpty()
    {
        var service = new GradeService();
        int[] grades = { };
        Assert.Throws<ArgumentNullException>(() => service.CountExcellent(grades));
    }
}
