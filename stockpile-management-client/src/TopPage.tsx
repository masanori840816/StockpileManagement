import { Link } from 'react-router-dom';
import type { JSX } from 'react/jsx-runtime';
import { useLiveQuery } from 'dexie-react-hooks';
import { db } from './stockpiles/ds';

export function TopPage(): JSX.Element {
    const currentStockpiles = useLiveQuery(() => {
        return db.stockpiles.toArray();
    }, []);

    return (
        <div className='w-full h-[38%] flex flex-row items-center justify-center'>
            <Link to='/pages/register/' className='h-full w-[18%]'>
                <div className='header-tab mr-[2%]'>Register</div>
            </Link>
            <div>
                {currentStockpiles?.map((stockpile) => (
                    <div key={stockpile.id}>
                        <p>製品名: {stockpile.name}</p>
                    </div>
                ))}
            </div>
        </div>
    );
}