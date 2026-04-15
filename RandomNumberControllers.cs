//RandomNumberControllers.cs
using Microsoft.AspNetCore.Mvc;
[ApiController]
public class RandomNumberController : ControllerBase
{
    private readonly TransientRandomNumberService t_1;
    private readonly TransientRandomNumberService t_2;
    private readonly TransientRandomNumberService t_3;


    private readonly ScopedRandomNumberService s_1;
    private readonly ScopedRandomNumberService s_2;
    private readonly ScopedRandomNumberService s_3;



    private readonly SingletonRandomNumberService sg_1;
    private readonly SingletonRandomNumberService sg_2;
    private readonly SingletonRandomNumberService sg_3;

    public RandomNumberController(TransientRandomNumberService t1, TransientRandomNumberService t2,TransientRandomNumberService t3,
                                 ScopedRandomNumberService s1, ScopedRandomNumberService s2,ScopedRandomNumberService s3,
                                 SingletonRandomNumberService sg1,SingletonRandomNumberService sg2 ,SingletonRandomNumberService sg3 )
    {
        t_1 = t1;
        t_2 = t2;
        t_3 = t3;

        s_1 = s1;
        s_2 = s2;
        s_3 = s3;

        sg_1 = sg1;
        sg_2 = sg2;
        sg_3 = sg3;
    }

    [HttpGet("/transient")]
    public IActionResult GetTransient()
    {
        return Ok(new
        {
            Type = "Transient",
            Description = "Every time a new instance is created",

            Number1 = t_1.GetNumbers(),
            Number2 = t_2.GetNumbers(),
            Number3 = t_3.GetNumbers(),

            Id1 = t_1.Id,
            Id2 = t_2.Id,
            Id3 = t_3.Id,

            SameInstance12 = t_1.Id == t_2.Id,
            SameInstance23 = t_2.Id == t_3.Id,
            SameInstance13 = t_1.Id == t_3.Id
        });
    }



    [HttpGet("/scoped")]
    public IActionResult GetScoped()
    {
        return Ok(new
        {
            Type = "Scoped",
            Description = "Same instance within a single request",

            Number1 = s_1.GetNumbers(),
            Number2 = s_2.GetNumbers(),
            Number3 = s_3.GetNumbers(),

            Id1 = s_1.Id,
            Id2 = s_2.Id,
            Id3 = s_3.Id,

            SameInstance12 = s_1.Id == s_2.Id,
            SameInstance23 = s_2.Id == s_3.Id,
            SameInstance13 = s_1.Id == s_3.Id
        });
    }



    [HttpGet("/singleton")]
    public IActionResult GetSingleton()
    {
        return Ok(new
        {
            Type = "Singleton",
            Description = "Same instance for entire application lifetime",

            Number1 = sg_1.GetNumbers(),
            Number2 = sg_2.GetNumbers(),
            Number3 = sg_3.GetNumbers(),

            Id1 = sg_1.Id,
            Id2 = sg_2.Id,
            Id3 = sg_3.Id,

            SameInstance12 = sg_1.Id == sg_2.Id,
            SameInstance23 = sg_2.Id == sg_3.Id,
            SameInstance13 = sg_1.Id == sg_3.Id
        });
    }
}