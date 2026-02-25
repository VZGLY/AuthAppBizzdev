DROP TABLE users
DROP TABLE roles

CREATE TABLE roles (
    id int PRIMARY KEY IDENTITY,
    name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE users (
    id UNIQUEIDENTIFIER PRIMARY KEY,
    email VARCHAR(100) NOT NULL UNIQUE,
	password VARCHAR(100) NOT NULL,
    role_id INT,
    CONSTRAINT fk_user_role 
        FOREIGN KEY (role_id) 
        REFERENCES Roles(id)
        ON DELETE SET NULL
);

GO

INSERT INTO Roles (name) VALUES ('admin');
INSERT INTO Roles (name) VALUES ('user');