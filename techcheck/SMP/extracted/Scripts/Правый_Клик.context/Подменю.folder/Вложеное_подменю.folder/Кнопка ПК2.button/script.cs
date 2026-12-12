using System;
using Renga;

var project = RengaApp.Project;
var modelObjs = project.Model.GetObjects();

int cntWalls = 0, cntColumns = 0, cntRooms = 0, cntDoors = 0, cntWindows = 0;
int cntBeams = 0, cntFloors = 0, cntRamps = 0, cntStairs = 0, cntWallFoundation = 0, cntIsolatedFoundation = 0;

for (int i = 0; i < modelObjs.Count; i++)
{
    var obj = modelObjs.GetByIndex(i);
    switch (obj.ObjectTypeS.ToUpper())
    {
        case "{F1A805FF-573D-F46B-FFBA-57F4BCCAA6ED}": cntRooms++; break;
        case "{4329112A-6B65-48D9-9DA8-ABF1F8F36327}": cntWalls++; break;
        case "{D9EE2442-E807-42FB-8FE5-9DCFE543035D}": cntColumns++; break;
        case "{1CFBA99C-01E7-4078-AE1A-3E2FF0673599}": cntDoors++; break;
        case "{2B02B353-2CA5-4566-88BB-917EA8460174}": cntWindows++; break;
        case "{63478188-7C88-4A6D-B891-9725F04A5BC7}": cntBeams++; break;
        case "{F5BD8BD8-39C1-47F8-8499-F673C580DFBE}": cntFloors++; break;
        case "{DEBDE004-AFCC-4DA8-8DD0-4223FF836ACD}": cntRamps++; break;
        case "{3F522F49-AEE2-4D73-9866-9B07CF336A69}": cntStairs++; break;
        case "{D7DD0293-DD65-4229-A64C-8B528D4E226F}": cntWallFoundation++; break;
        case "{6063816C-89FF-4C8F-A814-3BE6CB94128E}": cntIsolatedFoundation++; break;
    }
}

int total = cntWalls + cntColumns + cntBeams + cntFloors + cntRooms + cntDoors + cntWindows + cntStairs + cntRamps + cntWallFoundation + cntIsolatedFoundation;

Print("--- Подсчет объектов ---");
Print($"Стен: {cntWalls}");
Print($"Колонн: {cntColumns}");
Print($"Балок: {cntBeams}");
Print($"Перекрытий: {cntFloors}");
Print($"Помещений: {cntRooms}");
Print($"Дверей: {cntDoors}");
Print($"Окон: {cntWindows}");
Print($"Лестниц: {cntStairs}");
Print($"Пандусов: {cntRamps}");
Print($"Ленточных фундаментов: {cntWallFoundation}");
Print($"Столбчатых фундаментов: {cntIsolatedFoundation}");
Print("---");
Print($"Всего: {total}");
