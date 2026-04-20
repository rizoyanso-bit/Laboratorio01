async function getSaludo() {
  try {
    const response = await fetch('https://localhost:7023/Saludo');
    const data = await response.json();
    console.log("Respuesta recibida",data);
  } catch (error) {
    console.error('Error:', error);
  }
}

getSaludo();