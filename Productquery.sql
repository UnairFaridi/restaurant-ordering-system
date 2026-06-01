use PROJECTDBMS
create table PRODUCTS
(
pID int primary key identity,
pName nvarchar(50),
pPrice float,
CategoryID int,
Constraint cat_id Foreign key (CategoryID) References dbo.Category(cat_ID),
pImage image
)

select pID,pName,pPrice,CategoryID,c.cat_Name from PRODUCTS p inner join Category c on c.cat_ID = p.CategoryID
