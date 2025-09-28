use master;

if exists (select * from sys.databases where name='CarExercise')
	ALTER DATABASE [CarExercise] SET  SINGLE_USER WITH ROLLBACK IMMEDIATE
go
if exists (select * from sys.databases where name='CarExercise')
	drop database CarExercise;
go

create database CarExercise;
go

use CarExercise;

CREATE TABLE Cars (
    licenseplate VARCHAR(16) NOT NULL,
    make VARCHAR(128) NOT NULL,
	model VARCHAR(128) NOT NULL,
	color VARCHAR(128) NOT NULL,

	PRIMARY KEY (Licenseplate)
);