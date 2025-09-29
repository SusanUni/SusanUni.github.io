/* ====== Estilos globales ====== */
body {
  font-family: "Segoe UI", Arial, sans-serif;
  margin: 0;
  padding: 0;
  background: #f9f9f9;
  color: #333;
  line-height: 1.6;
}

/* ====== Header ====== */
header {
  background: #4CAF50;
  color: white;
  text-align: center;
  padding: 30px 20px;
}

header h1 {
  margin: 0;
  font-size: 2.2rem;
}

header p {
  margin: 10px 0;
  font-size: 1.1rem;
}

header nav {
  margin-top: 15px;
}

header nav a {
  margin: 0 12px;
  color: white;
  text-decoration: none;
  font-weight: bold;
  transition: color 0.3s ease;
}

header nav a:hover {
  color: #dfffe0;
}

/* ====== Secciones ====== */
section {
  padding: 40px 20px;
  max-width: 900px;
  margin: auto;
}

h2 {
  color: #4CAF50;
  margin-bottom: 20px;
}

/* ====== Sobre mí ====== */
.about-container {
  display: flex;
  align-items: center;
  gap: 20px;
  flex-wrap: wrap;
}

.profile-pic {
  width: 160px;
  height: 160px;
  border-radius: 50%;
  object-fit: cover;
  border: 4px solid #4CAF50;
  box-shadow: 0 4px 8px rgba(0,0,0,0.2);
}

.about-text {
  flex: 1;
  font-size: 1rem;
}

/* ====== Proyectos ====== */
#repos-container {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 15px;
}

.repo-card {
  background: white;
  border: 1px solid #ddd;
  border-radius: 10px;
  padding: 20px;
  box-shadow: 0 2px 8px rgba(0,0,0,0.1);
  transition: transform 0.2s ease, box-shadow 0.2s ease;
}

.repo-card h3 {
  margin: 0 0 10px;
  font-size: 1.2rem;
}

.repo-card a {
  text-decoration: none;
  color: #4CAF50;
  font-weight: bold;
}

.repo-card a:hover {
  text-decoration: underline;
}

.repo-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 4px 12px rgba(0,0,0,0.15);
}

/* ====== Contacto ====== */
#contact p {
  margin: 8px 0;
  font-size: 1rem;
}

#contact a {
  color: #4CAF50;
  text-decoration: none;
}

#contact a:hover {
  text-decoration: underline;
}

/* ====== Footer ====== */
footer {
  text-align: center;
  padding: 20px;
  background: #333;
  color: white;
  margin-top: 30px;
  font-size: 0.9rem;
}
