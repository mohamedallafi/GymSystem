# Gym Membership Management System

**Student:** ITEC420 Student — **Student ID:** 22901510
**Course project** written in the same style as the ITEC420 lab examples (ASP.NET Web Forms, C#, ADO.NET, SQL Server LocalDB).

Gym staff can log in, manage members and membership plans, assign memberships to members, record payments, and view memberships.

---

## 1. How to run it

Everything is inside this `22901510 itec420` folder, including the database script
`GymSystem\Database.sql` (tables + sample data).

1. Open `GymSystem.sln` in Visual Studio.
2. Press **F5** (or Ctrl+F5) to run. The start page is `Login.aspx`.
   The connection string in `GymSystem\Web.config` attaches the database file:

   ```xml
   <add name="ConnStr"
        connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\GymDB.mdf;Initial Catalog=GymDB;Integrated Security=True;Connect Timeout=30"
        providerName="System.Data.SqlClient" />
   ```

3. Create the database:
   - Run the project once in Visual Studio (F5) so LocalDB attaches `App_Data\GymDB.mdf`.
   - Then run `GymSystem\Database.sql` in **SQL Server Object Explorer → (LocalDB)\MSSQLLocalDB → New Query**.
   It creates the tables and inserts the sample data.

4. Log in with the default staff account below.

**Default login**

| Username | Password |
|---|---|
| `admin` | `admin123` |

Sample data comes with the script: 3 members and 3 membership plans.

> The project targets **.NET Framework 4.5** (installed with Visual Studio).
> If you ever see "Project Target Framework Not Installed", pick the option to change the target
> to the installed version (e.g. .NET Framework 4.5) and change `4.5` in `Web.config` to match if needed.

---

## 2. Pages and what they do

| Page | Purpose | Main controls |
|---|---|---|
| `Login.aspx` | Staff login. Checks `Users` with `ExecuteScalar`; stores `USERID` + `FULLNAME` in `Session` and redirects to `MainMenu.aspx`. | `TbUsername`, `TbPassword`, `BtnLogin`, `LblMsg` |
| `MainMenu.aspx` | Navigation to all modules + `GridView` of all members. Logout button. Guards every page: if `Session["USERID"]` is null → redirect to Login. | `HlAddMember`, `HlUpdateMember`, `HlDeleteMember`, `HlAddPlan`, `HlUpdatePlan`, `HlDeletePlan`, `HlAssignMembership`, `HlViewMemberships`, `HlRecordPayment`, `GvList`, `LbtnLogout`, `LblWelcome` |
| `AddMember.aspx` | Add a member (`INSERT INTO Members`, `STATUS = 'R'`) and list active members. | `TbMemberNo`, `TbName`, `TbSurname`, `TbPhone`, `TbEmail`, `BtnAdd`, `GvList`, `LblMsg` |
| `UpdateMember.aspx` | Select a member from the `GridView` (details load into the textboxes), edit and save with `UPDATE`. | `GvList` (Select button, `DataKeyNames="MEMBERNO,NAME,SURNAME,PHONE,EMAIL"`), `TbMemberNo`, `TbName`, `TbSurname`, `TbPhone`, `TbEmail`, `BtnUpdate` |
| `DeleteMember.aspx` | Select a member from the `GridView`, then delete with `DELETE FROM Members`. | `GvList` (Select button), `LblSelectedMember`, `BtnDelete` |
| `AddPlan.aspx` | Add a membership plan (`INSERT INTO MembershipPlans`) and list all plans. | `TbPlanName`, `TbPrice`, `TbDuration`, `BtnAdd`, `GvList`, `LblMsg` |
| `UpdatePlan.aspx` | Select a plan from the `GridView`, edit and save with `UPDATE`. | `GvList` (Select button, `DataKeyNames="PLANID,PLANNAME,PRICE,DURATIONMONTHS"`), `TbPlanName`, `TbPrice`, `TbDuration`, `BtnUpdate` |
| `DeletePlan.aspx` | Select a plan from the `GridView`, then delete with `DELETE FROM MembershipPlans`. | `GvList` (Select button), `LblSelectedPlan`, `BtnDelete` |
| `AssignMembership.aspx` | Pick a member and a plan, set start/end dates, then **Assign** (`INSERT INTO MemberMemberships`). | `DdlMember`, `DdlPlan`, `TbStartDate`, `TbEndDate`, `BtnAssign`, `LblMsg` |
| `ViewMemberships.aspx` | List all memberships with member name, plan name, dates and status. | `GvList` |
| `RecordPayment.aspx` | List active memberships; select one and **Record Payment** (`INSERT INTO Payments`). | `DdlMembership`, `TbAmount`, `BtnRecord`, `LblMsg` |

---

## 3. Database (`GymDB`)

| Table | Columns | Notes |
|---|---|---|
| `Users` | `USERID` (PK, identity), `USERNAME`, `PASSWORD`, `FULLNAME`, `ACTIVE` | Staff who can log in |
| `Members` | `MEMBERNO` (PK), `NAME`, `SURNAME`, `PHONE`, `EMAIL`, `JOINDATE`, `STATUS` | `STATUS = 'R'` means active |
| `MembershipPlans` | `PLANID` (PK, identity), `PLANNAME`, `PRICE`, `DURATIONMONTHS`, `STATUS` | Gym membership plans |
| `MemberMemberships` | `MEMBERSHIPID` (PK, identity), `MEMBERNO` (FK), `PLANID` (FK), `STARTDATE`, `ENDDATE`, `STATUS` | Links a member to a plan |
| `Payments` | `PAYMENTID` (PK, identity), `MEMBERSHIPID` (FK), `AMOUNT`, `PAYMENTDATE`, `STATUS` | Payments for memberships |

---

## 4. Style followed (the professor's patterns)

- **Connection string** in `Web.config` named `ConnStr`, read with
  `ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString`.
- **Connected ADO.NET** for writes: `SqlConnection` → `SqlCommand` with `@parameters` via
  `Parameters.AddWithValue(...)` → `conn.Open()` → `ExecuteNonQuery()` → `conn.Close()`.
- **Disconnected ADO.NET** for grids: `SqlDataAdapter DaList` → `DataTable` → `GvList.DataSource = dt` → `GvList.DataBind()`.
- **Private `Load...()` helper** for each grid, called from `Page_Load` and again after every add/update/delete.
- **Row select/delete** through `GridView`: `AutoGenerateSelectButton="True"`, `DataKeyNames`, `OnSelectedIndexChanged`, then `GvList.SelectedDataKey["COLUMN"].ToString()`.
- **Error handling**: `try { ... } catch (Exception ex) { LblMsg.Text = ex.Message; }`.
- **Naming style**:

| Prefix | Used for | Examples |
|---|---|---|
| `Tb` | TextBox | `TbUsername`, `TbMemberNo`, `TbName`, `TbSurname`, `TbPlanName` |
| `Btn` | Button | `BtnLogin`, `BtnAdd`, `BtnUpdate`, `BtnDelete`, `BtnAssign`, `BtnRecord` |
| `Lbl` | Label | `LblMsg`, `LblSelectedMember`, `LblWelcome` |
| `Gv` | GridView | `GvList` |
| `Hl` | HyperLink | `HlAddMember`, `HlUpdateMember`, `HlAddPlan`, `HlAssignMembership` |
| `Ddl` | DropDownList | `DdlMember`, `DdlPlan`, `DdlMembership` |
| `conn` | SqlConnection | always `conn` |
| `Cmd___` | SqlCommand | `CmdLogin`, `CmdInsert`, `CmdUpdate`, `CmdDelete` |
| `Da___` | SqlDataAdapter | `DaList` |
| `dt___` | DataTable | `dtMember`, `dtPlan`, `dtMemship` |
| `cnt___` | count result | `cntUser` |

## 5. Project files

```
22901510 itec420\
├── GymSystem.sln
├── README.md
└── GymSystem\
    ├── GymSystem.csproj
    ├── Database.sql            ← creates the tables + sample data
    ├── Web.config              ← ConnStr connection string
    ├── App_Data\               ← GymDB.mdf goes here after attaching
    ├── Global.asax / Global.asax.cs
    ├── Properties\AssemblyInfo.cs
    ├── Default.aspx            ← redirects root URL to Login.aspx
    ├── Login.aspx
    ├── MainMenu.aspx
    ├── AddMember.aspx
    ├── UpdateMember.aspx
    ├── DeleteMember.aspx
    ├── AddPlan.aspx
    ├── UpdatePlan.aspx
    ├── DeletePlan.aspx
    ├── AssignMembership.aspx
    ├── ViewMemberships.aspx
    └── RecordPayment.aspx
```
