
function Home({user}) {

  

  return (
    <div>
      <h1>Home Page</h1>
      {user && <p>Welcome, {user.name} [ {user.id} ]!</p>}
    </div>
  );
}

export default Home;