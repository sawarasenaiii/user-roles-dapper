CREATE TABLE IF NOT EXISTS Users (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL
);

CREATE TABLE IF NOT EXISTS Roles (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS UserRoles (
    UserId INT NOT NULL REFERENCES Users(Id),
    RoleId INT NOT NULL REFERENCES Roles(Id),
    PRIMARY KEY (UserId, RoleId)
);

INSERT INTO Roles (Name) VALUES
    ('Admin'),
    ('Manager'),
    ('Developer'),
    ('Tester');

INSERT INTO Users (Name, Email) VALUES
    ('Alice Johnson', 'alice@example.com'),
    ('Bob Smith', 'bob@example.com'),
    ('Charlie Brown', 'charlie@example.com'),
    ('Diana Prince', 'diana@example.com'),
    ('Eve Williams', 'eve@example.com');

INSERT INTO UserRoles (UserId, RoleId) VALUES
    (1, 1),
    (1, 3),
    (2, 3),
    (2, 4),
    (3, 2),
    (3, 3),
    (4, 1),
    (4, 2),
    (5, 4);
