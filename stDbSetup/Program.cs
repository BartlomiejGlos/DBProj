using DBModel;
using DBModel.Models;

using Microsoft.EntityFrameworkCore;

using stDbSetup;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;


Console.ReadLine();
var ctx = new ItemsDbContext();

ctx.SaveChanges();

App app = new();
await app.StartMenuFlowAsync();


Console.ReadLine();


