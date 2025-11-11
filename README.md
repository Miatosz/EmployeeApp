
##  Architektura i podejście

Projekt został podzielony zgodnie z zasadami Clean Architecture i SOLID.

###  Struktura
```
/Models  → encje domenowe z walidacją atrybutami  
/Services → logika domenowa
/Services/Interfaces → interfejsy do DI i testowania  
/Tests → testy jednostkowe serwisów  
```

###  Kluczowe serwisy
- EmployeeStructureService
  Buduje hierarchię relacji przełożony–podwładny i zwraca poziom zależności między pracownikami.  
  Wykorzystuje iterację w górę hierarchii (`while (superior != null)`) i dodaje relacje z poziomami.

- EmployeeVacationService 
  Serwis odpowiedzialny za:
  - obliczanie pozostałych dni urlopu,
  - obsługę częściowych urlopów godzinowych,
  - walidację pakietu urlopowego względem roku,
  - zwracanie informacji, czy pracownik może złożyć nowy wniosek urlopowy.

---

##  Testy jednostkowe

Zaimplementowane przy użyciu xUnit.  
Pokrywają przypadki:
- pracownik może złożyć wniosek urlopowy,
- pracownik nie może złożyć wniosku (brak dni),
- częściowy urlop godzinowy (4h → 0.5 dnia),
- poprawne liczenie dni przy wielu wnioskach w roku bieżącym.


---

##  SQL 

### a) Pracownicy z zespołu “.NET” z co najmniej jednym urlopem w 2019
```sql
SELECT emp.*
FROM Employee emp
    INNER JOIN Team t ON t.Id = emp.TeamId
    INNER JOIN Vacation v ON v.EmployeeId = emp.Id
WHERE 
    t.Name = '.NET'
AND 
    YEAR(v.DateSince) = 2019;
```

### b) Liczba dni urlopowych wykorzystanych w bieżącym roku
```sql
SELECT emp.*, SUM(DATEDIFF(DAY, v.dateSince, v.dateUntil) + 1) AS UsedDays
FROM Employee emp
    INNER JOIN Vacation v ON v.employeeId = emp.Id
WHERE
    YEAR(v.dateSince) = YEAR(GETDATE())
    AND v.dateUntil < GETDATE()
GROUP BY
    emp.Id,
    emp.Name,
    emp.TeamId,
    emp.VacationPackageId;
```

### b) Liczba dni urlopowych wykorzystanych w bieżącym roku, jesli uwzględnimy częsciowe godziny
```sql
SELECT emp.Id, emp.Name, emp.TeamId, emp.VacationPackageId,
    SUM(CASE WHEN v.isPartialVacation = 0 THEN DATEDIFF(DAY, v.dateSince, v.dateUntil) + 1 ELSE 0 END)
    +
    FLOOR(SUM(CASE WHEN v.isPartialVacation = 1 THEN v.numberOfHours ELSE 0 END) / 8.0) AS UsedDays
FROM Employee emp
    INNER JOIN Vacation v ON v.employeeId = emp.Id
WHERE
    YEAR(v.dateSince) = YEAR(GETDATE())
    AND v.dateUntil < GETDATE()
GROUP BY
    emp.Id,
    emp.Name,
    emp.TeamId,
    emp.VacationPackageId;
```

### c) Zespoły, w których nikt nie brał urlopu w 2019
```sql
SELECT t.*
FROM Team t
WHERE t.Id NOT IN (
    SELECT DISTINCT e.TeamId
    FROM Vacation v
             JOIN Employee e ON e.Id = v.EmployeeId
    WHERE v.dateSince >= '2019-01-01'
      AND v.dateUntil  < '2020-01-01'
);
```


## Krótkie podsumowanie podejścia

Postawiłem na czytelność, testowalność i czystość logiki domenowej
- Logika biznesowa została wydzielona do czystych serwisów domenowych, bez zależności od infrastruktury.
- Interfejsy ułatwiają mockowanie i testy jednostkowe.
- Kod zawiera walidację danych wejściowych i obsługę błędów domenowych.
- Zastosowane wzorce: Domain Service oraz Dependency Injection.



