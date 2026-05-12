
using Lab_2;

var data = new StudentData();
var logic = new StudentLogic(data);
var ui = new StudentUI(logic);

ui.Run();
