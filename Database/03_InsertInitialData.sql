

INSERT INTO country (country_name, iso_code) VALUES
('Colombia', 'COL'),
('México', 'MEX'),
('Argentina', 'ARG'),
('España', 'ESP'),
('Estados Unidos', 'USA');

INSERT INTO state (country_id, state_name, state_code) VALUES
(1, 'Antioquia', '05'),
(1, 'Cundinamarca', '25'),
(1, 'Valle del Cauca', '76'),
(1, 'Atlántico', '08'),
(1, 'Santander', '68');

INSERT INTO state (country_id, state_name, state_code) VALUES
(2, 'Ciudad de México', 'CDMX'),
(2, 'Jalisco', 'JAL'),
(2, 'Nuevo León', 'NL');

INSERT INTO city (state_id, city_name, city_code) VALUES
(1, 'Medellín', '001'),
(1, 'Envigado', '266'),
(1, 'Bello', '088'),
(1, 'Itagüí', '360'),
(1, 'Sabaneta', '631');

INSERT INTO city (state_id, city_name, city_code) VALUES
(2, 'Bogotá D.C.', '001'),
(2, 'Soacha', '758'),
(2, 'Chía', '175'),
(2, 'Zipaquirá', '899'),
(2, 'Facatativá', '269');

INSERT INTO city (state_id, city_name, city_code) VALUES
(3, 'Cali', '001'),
(3, 'Palmira', '520'),
(3, 'Buenaventura', '109'),
(3, 'Tuluá', '834'),
(3, 'Cartago', '130');

INSERT INTO city (state_id, city_name, city_code) VALUES
(4, 'Barranquilla', '001'),
(4, 'Soledad', '758'),
(4, 'Malambo', '433'),
(4, 'Puerto Colombia', '573');

INSERT INTO city (state_id, city_name, city_code) VALUES
(5, 'Bucaramanga', '001'),
(5, 'Floridablanca', '276'),
(5, 'Girón', '307'),
(5, 'Piedecuesta', '547');

INSERT INTO city (state_id, city_name, city_code) VALUES
(6, 'Benito Juárez', 'BJ'),
(6, 'Coyoacán', 'COY'),
(6, 'Miguel Hidalgo', 'MH');

INSERT INTO city (state_id, city_name, city_code) VALUES
(7, 'Guadalajara', 'GDL'),
(7, 'Zapopan', 'ZAP'),
(7, 'Tlaquepaque', 'TLQ');

INSERT INTO city (state_id, city_name, city_code) VALUES
(8, 'Monterrey', 'MTY'),
(8, 'San Pedro Garza García', 'SPG'),
(8, 'Guadalupe', 'GUA');
