import React from "react";

type NavCardProps = {
  title: string;
  onClick: () => void;
};

const NavCard: React.FC<NavCardProps> = ({ title, onClick }) => {
  return (
    <div style={styles.card} onClick={onClick}>
      <h3 style={styles.title}>{title}</h3>
    </div>
  );
};

const styles = {
  card: {
    cursor: "pointer",
    border: "1px solid #ccc",
    borderRadius: "8px",
    padding: "20px",
    textAlign: "center" as const,
    width: "200px",
    boxShadow: "0px 2px 4px rgba(0,0,0,0.1)",
    transition: "transform 0.2s",
  },
  title: {
    margin: 0,
    fontSize: "16px",
  },
};

export default NavCard;
