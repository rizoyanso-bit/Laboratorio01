async function getSaludo() {
  try {
    const response = await fetch('http://localhost:3005/Saludo');
    const data = await response.json();
    console.log("Respuesta recibida",data);
  } catch (error) {
    console.error('Error:', error);
  }
}

getSaludo();


document.getElementById('btn').onclick = async () => {
    const termino = document.getElementById('termino').value;
    const categoria = document.getElementById('categoria').value;
    
    const res = await fetch(`http://localhost:3005/api/Buscar?termino=${termino}&categoria=${categoria}`);
    const data = await res.json();
    
    const div = document.getElementById('resultado');
    div.innerHTML = `Término: ${data.termino}<br>Categoría: ${data.categoria}`;
    div.style.display = 'block';
};